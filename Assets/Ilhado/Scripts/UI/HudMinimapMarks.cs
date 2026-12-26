using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class HudMinimap
    {
        const float markSize = 40f;

        class MarkBlip
        {
            public Blip blip;
            public MarkPin pin;
            public MapMarks.View view;
            public int version = -1;
            public bool edge;
        }

        readonly List<MarkBlip> markBlips = new List<MarkBlip>();

        public int visibleMarks { get; private set; }

        MarkBlip CreateMark()
        {
            var middle = new Vector2(0.5f, 0.5f);
            var mark = new MarkBlip { blip = new Blip { pointing = false } };
            Blip blip = mark.blip;
            blip.rect = UiKit.CreateRect("Marca", overlay);
            UiKit.Place(blip.rect, middle, middle, Vector2.zero, Vector2.zero);
            blip.pointer = UiKit.CreateRect("Direcao", blip.rect);
            UiKit.Place(blip.pointer, middle, middle, Vector2.zero, Vector2.zero);
            blip.pointerIcon = UiKit.Panel(blip.pointer, "Ponta", Color.white, false);
            blip.pointerIcon.sprite = MapIcons.arrowSprite;
            UiKit.Place(blip.pointerIcon.rectTransform, middle, middle, new Vector2(0f, 15f), new Vector2(13f, 13f));
            blip.pointer.gameObject.SetActive(false);
            mark.pin = MarkPin.Create(blip.rect, markSize);
            Hide(blip);
            return mark;
        }

        void UpdateMarks()
        {
            MapMarks marks = MapMarks.instance;
            int count = marks != null ? marks.visible.Count : 0;
            int seen = 0;
            while (markBlips.Count < count) markBlips.Add(CreateMark());
            for (int i = 0; i < markBlips.Count; i++)
            {
                MarkBlip mark = markBlips[i];
                if (i >= count)
                {
                    Hide(mark.blip);
                    continue;
                }
                MapMarks.View view = marks.visible[i];
                if (mark.view != view || mark.version != marks.version)
                {
                    mark.view = view;
                    mark.version = marks.version;
                    mark.pin.Set(view.data.icon, MarkStyle.ColorOf(view));
                    mark.blip.pointerIcon.color = MarkStyle.ColorOf(view);
                }
                bool outside = Place(mark.blip, view.position, view.isQuick || view.id == marks.followedId, out float angle);
                if (!mark.blip.shown) continue;
                seen++;
                mark.pin.SetBadge(outside);
                Point(mark.blip, outside, angle);
                float beat = view.isQuick ? 1f + 0.12f * Mathf.Sin(clock * 6f) : 1f;
                mark.pin.rect.localScale = new Vector3(beat, beat, 1f);
            }
            visibleMarks = seen;
        }
    }
}
