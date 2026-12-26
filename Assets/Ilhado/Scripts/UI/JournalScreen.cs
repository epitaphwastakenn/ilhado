using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public class JournalScreen : UiScreen, IMenuFocus
    {
        sealed class Cell
        {
            public PaperInfo info;
            public RectTransform rect;
            public Button button;
            public float tilt;
            public bool filled;
        }

        const int widest = 5;
        const int narrowest = 2;
        const float cellWidth = 208f;
        const float cellHeight = 238f;
        const float cellGap = 12f;
        const float edgeRoom = 72f;
        const float focusRoom = 34f;
        const int thumbsPerFrame = 2;

        readonly List<Cell> cells = new List<Cell>();
        RectTransform window;
        RectTransform content;
        ScrollRect scroll;
        int columns;
        UiCoreTween tween;
        Button closeButton;
        GameObject seen;
        string lastOpened;

        public ScrollRect view => scroll;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, new Color(0f, 0f, 0f, 0.72f));
            window = UiCoreStyle.Window(rect, "Window", "Arquivos", new Vector2(600f, 400f), out RectTransform body, out TextMeshProUGUI title);
            closeButton = UiCoreStyle.CloseButton((RectTransform)title.transform.parent, Close);
            scroll = UiCoreStyle.ScrollArea(body, "Rolagem", out content);
            UiKit.Stretch((RectTransform)scroll.transform);
            scroll.scrollSensitivity = 62f;
            tween = UiCoreTween.Attach(window, 0.14f);
            if (root.headless) return;
            for (int i = 0; i < SecretPapers.all.Length; i++) if (SecretJournal.Knows(SecretPapers.all[i].id)) PaperSheet.Prepare(SecretPapers.all[i]);
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            SecretJournal.Refresh();
            lastOpened = null;
            Refill();
            tween.In(new Vector2(0f, -18f));
            FocusDefault();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            Sfx.Play(SfxId.UiClose, 0.45f);
            Empty();
        }

        public void FocusDefault()
        {
            Selectable target = cells.Count > 0 ? cells[0].button : closeButton;
            for (int i = 0; i < cells.Count; i++) if (cells[i].info.id == lastOpened) target = cells[i].button;
            UiCoreStyle.Select(target);
        }

        void Empty()
        {
            for (int i = 0; i < cells.Count; i++) if (cells[i].rect != null) Destroy(cells[i].rect.gameObject);
            cells.Clear();
            seen = null;
        }

        void Refill()
        {
            Empty();
            var ids = new List<string>();
            for (int i = 0; i < SecretJournal.found.Count; i++) if (SecretPapers.Find(SecretJournal.found[i]) != null) ids.Add(SecretJournal.found[i]);
            if (SecretJournal.isComplete) ids.Add(SecretPapers.lastId);
            columns = Mathf.Clamp(ids.Count, narrowest, widest);
            int rows = Mathf.Max(1, (ids.Count + columns - 1) / columns);
            float tall = rows * (cellHeight + cellGap) - cellGap;
            float around = UiCoreStyle.headerHeight + UiTheme.gapLarge * 2f;
            float most = Mathf.Max(cellHeight, rect.rect.height - edgeRoom * 2f - around);
            bool rolls = tall > most;
            float bar = rolls ? UiCoreStyle.scrollbarSpace : 0f;
            window.sizeDelta = new Vector2(columns * (cellWidth + cellGap) - cellGap + UiTheme.gapLarge * 2f + bar, around + Mathf.Min(tall, most));
            UiKit.Stretch(scroll.viewport, 0f, bar, 0f, 0f);
            content.sizeDelta = new Vector2(0f, tall);
            content.anchoredPosition = Vector2.zero;
            scroll.velocity = Vector2.zero;
            for (int i = 0; i < ids.Count; i++) Add(SecretPapers.Find(ids[i]), i);
            Join();
            Canvas.ForceUpdateCanvases();
            FillThumbs(int.MaxValue);
        }

        void Join()
        {
            for (int i = 0; i < cells.Count; i++)
            {
                int row = i / columns;
                Selectable up = row > 0 ? cells[i - columns].button : closeButton;
                Selectable down = i + columns < cells.Count ? cells[i + columns].button : row < (cells.Count - 1) / columns ? cells[cells.Count - 1].button : null;
                cells[i].button.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = up, selectOnDown = down, selectOnLeft = i > 0 ? cells[i - 1].button : null, selectOnRight = i + 1 < cells.Count ? cells[i + 1].button : null };
            }
            closeButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnDown = cells.Count > 0 ? cells[0].button : null, selectOnLeft = cells.Count > 0 ? cells[0].button : null };
        }

        void Add(PaperInfo info, int slot)
        {
            Image back = UiKit.Panel(content, "Sheet", Color.white);
            UiCoreStyle.TopLeft(back.rectTransform, slot % columns * (cellWidth + cellGap), slot / columns * (cellHeight + cellGap), cellWidth, cellHeight);
            var button = back.gameObject.AddComponent<Button>();
            button.targetGraphic = back;
            UiCoreStyle.Paint(button, UiTheme.row, UiTheme.rowHover);
            ColorBlock colors = button.colors;
            colors.selectedColor = GameInput.usingPad ? UiTheme.rowSelectedHover : colors.selectedColor;
            button.colors = colors;
            button.onClick.AddListener(() => Read(info.id));
            TextMeshProUGUI label = UiKit.Label(back.transform, "Title", info.title, UiTheme.tinySize, UiTheme.text, TextAlignmentOptions.Center);
            UiKit.Place(label.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 7f), new Vector2(cellWidth - 16f, 36f));
            cells.Add(new Cell { info = info, rect = back.rectTransform, button = button, tilt = (slot * 37 % 7 - 3) * 0.7f });
        }

        void Read(string id)
        {
            lastOpened = id;
            root.OpenPaper(id, false);
        }

        void FillThumbs(int budget)
        {
            float from = content.anchoredPosition.y;
            float reach = scroll.viewport.rect.height;
            float margin = budget == int.MaxValue ? 0f : cellHeight;
            for (int i = 0; i < cells.Count && budget > 0; i++)
            {
                Cell cell = cells[i];
                float top = -cell.rect.anchoredPosition.y;
                if (cell.filled || top + cellHeight < from - margin || top > from + reach + margin) continue;
                cell.filled = true;
                budget--;
                RectTransform thumb = PaperSheet.Thumb(cell.rect, cell.info, 132f);
                thumb.SetAsFirstSibling();
                thumb.anchoredPosition = new Vector2(0f, 20f);
                thumb.localEulerAngles = new Vector3(0f, 0f, cell.tilt);
            }
        }

        void Update()
        {
            if (!isOpen || cells.Count == 0) return;
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (selected != seen)
            {
                seen = selected;
                for (int i = 0; selected != null && i < cells.Count; i++) if (cells[i].button.gameObject == selected) UiCoreStyle.Reveal(scroll, cells[i].rect, focusRoom);
            }
            FillThumbs(thumbsPerFrame);
        }
    }
}
