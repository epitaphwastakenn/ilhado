using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class HudCompass
    {
        const float markRange = 300f;
        const float markIcon = 17f;

        class MapMarkView
        {
            public PoiMark mark;
            public Image shade;
            public MapMarks.View view;
            public int version = -1;
        }

        readonly List<MapMarkView> mapMarks = new List<MapMarkView>();

        public int visibleMarks { get; private set; }

        MapMarkView CreateMapMark()
        {
            var created = new MapMarkView { mark = CreatePoiMark() };
            var middle = new Vector2(0.5f, 0.5f);
            Image icon = created.mark.diamond;
            created.shade = UiKit.Panel(created.mark.rect, "Sombra", MarkStyle.ink, false);
            UiKit.Place(created.shade.rectTransform, middle, middle, new Vector2(1f, -1.5f), new Vector2(markIcon, markIcon));
            created.shade.transform.SetAsFirstSibling();
            icon.rectTransform.localRotation = Quaternion.identity;
            icon.rectTransform.sizeDelta = new Vector2(markIcon, markIcon);
            created.mark.distance.rectTransform.anchoredPosition = new Vector2(5f, 0f);
            return created;
        }

        void UpdateMapMarks(PlayerAgent local, float heading)
        {
            MapMarks marks = MapMarks.instance;
            int count = marks != null && Game.worldReady ? marks.visible.Count : 0;
            while (mapMarks.Count < count) mapMarks.Add(CreateMapMark());
            for (int i = 0; i < mapMarks.Count; i++) mapMarks[i].mark.wanted = false;
            visibleMarks = 0;
            for (int turn = 0; turn < 3; turn++)
            {
                for (int i = 0; i < count; i++) if (TurnOf(marks, i) == turn) ShowMapMark(marks, i, local, heading, turn < 2);
            }
            for (int i = 0; i < mapMarks.Count; i++)
            {
                PoiMark mark = mapMarks[i].mark;
                if (mark.wanted == mark.shown) continue;
                mark.shown = mark.wanted;
                mark.rect.gameObject.SetActive(mark.shown);
            }
        }

        static int TurnOf(MapMarks marks, int index) => marks.visible[index].id == marks.followedId ? 0 : marks.visible[index].isQuick ? 1 : 2;

        void ShowMapMark(MapMarks marks, int index, PlayerAgent local, float heading, bool pinned)
        {
            MapMarkView shown = mapMarks[index];
            MapMarks.View view = marks.visible[index];
            PoiMark mark = shown.mark;
            Vector3 position = local.transform.position;
            float dx = view.position.x - position.x;
            float dz = view.position.z - position.z;
            float away = Mathf.Sqrt(dx * dx + dz * dz);
            if (away < 3f || !pinned && away > markRange) return;
            float limit = stripWidth * 0.5f - 16f;
            float x = BearingTo(view.position, position, heading) * stripWidth / visibleDegrees;
            if (pinned)
            {
                bool edge = Mathf.Abs(x) >= limit;
                x = Mathf.Clamp(x, -limit, limit);
                for (int step = 0; edge && step < 3 && Touches(x < 0f ? x : x - markSpan, markSpan); step++) x -= Mathf.Sign(x) * (markSpan + 18f);
            }
            else if (Mathf.Abs(x) > limit || Touches(x, markSpan)) return;
            if (shown.view != view || shown.version != marks.version)
            {
                shown.view = view;
                shown.version = marks.version;
                mark.diamond.sprite = MarkStyle.Icon(view.data.icon);
                shown.shade.sprite = mark.diamond.sprite;
                mark.diamond.color = MarkStyle.ColorOf(view);
            }
            Flip(mark, pinned && x > limit - markSpan);
            bool covered = pinned && Touches(mark.flipped ? x - markSpan : x, markSpan);
            if (mark.compact != covered)
            {
                mark.compact = covered;
                mark.distance.enabled = !covered;
            }
            spans.Add(covered ? new Vector2(x - markSide, x + markSide) : mark.flipped ? new Vector2(x - markSpan, x + markSide) : new Vector2(x - markSide, x + markSpan));
            mark.wanted = true;
            visibleMarks++;
            UiKit.Move(mark.rect, ref mark.place, new Vector2(x, -2f));
            int meters = Mathf.RoundToInt(away);
            if (meters == mark.shownMeters) return;
            mark.shownMeters = meters;
            mark.distance.SetText("{0}m", meters);
        }
    }
}
