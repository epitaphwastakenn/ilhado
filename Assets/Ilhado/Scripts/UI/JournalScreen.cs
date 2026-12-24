using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class JournalScreen : UiScreen, IMenuFocus
    {
        const int widest = 5;
        const int narrowest = 2;
        const float cellWidth = 208f;
        const float cellHeight = 238f;
        const float cellGap = 12f;

        readonly List<GameObject> cells = new List<GameObject>();
        RectTransform body;
        RectTransform window;
        int columns;
        UiCoreTween tween;
        Button closeButton;
        Selectable first;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, new Color(0f, 0f, 0f, 0.72f));
            window = UiCoreStyle.Window(rect, "Window", "Arquivos", new Vector2(600f, 400f), out body, out TextMeshProUGUI title);
            closeButton = UiCoreStyle.CloseButton((RectTransform)title.transform.parent, Close);
            tween = UiCoreTween.Attach(window, 0.14f);
            if (root.headless) return;
            for (int i = 0; i < SecretPapers.all.Length; i++) if (SecretJournal.Knows(SecretPapers.all[i].id)) PaperSheet.Prepare(SecretPapers.all[i]);
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            SecretJournal.Refresh();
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

        public void FocusDefault() => UiCoreStyle.Select(first != null ? first : closeButton);

        void Empty()
        {
            for (int i = 0; i < cells.Count; i++) if (cells[i] != null) Destroy(cells[i]);
            cells.Clear();
            first = null;
        }

        void Refill()
        {
            Empty();
            var ids = new List<string>();
            for (int i = 0; i < SecretJournal.found.Count; i++) if (SecretPapers.Find(SecretJournal.found[i]) != null) ids.Add(SecretJournal.found[i]);
            if (SecretJournal.isComplete) ids.Add(SecretPapers.lastId);
            columns = Mathf.Clamp(ids.Count, narrowest, widest);
            int rows = Mathf.Max(1, (ids.Count + columns - 1) / columns);
            window.sizeDelta = new Vector2(columns * (cellWidth + cellGap) - cellGap + UiTheme.gapLarge * 2f, UiCoreStyle.headerHeight + rows * (cellHeight + cellGap) - cellGap + UiTheme.gapLarge * 2f);
            for (int i = 0; i < ids.Count; i++) Cell(SecretPapers.Find(ids[i]), i);
        }

        void Cell(PaperInfo info, int slot)
        {
            Image back = UiKit.Panel(body, "Sheet", Color.white);
            UiCoreStyle.TopLeft(back.rectTransform, slot % columns * (cellWidth + cellGap), slot / columns * (cellHeight + cellGap), cellWidth, cellHeight);
            cells.Add(back.gameObject);
            RectTransform thumb = PaperSheet.Thumb(back.transform, info, 132f);
            thumb.anchoredPosition = new Vector2(0f, 20f);
            thumb.localEulerAngles = new Vector3(0f, 0f, (slot * 37 % 7 - 3) * 0.7f);
            var button = back.gameObject.AddComponent<Button>();
            button.targetGraphic = back;
            UiCoreStyle.Paint(button, UiTheme.row, UiTheme.rowHover);
            string id = info.id;
            button.onClick.AddListener(() => root.OpenPaper(id, false));
            if (first == null) first = button;
            TextMeshProUGUI label = UiKit.Label(back.transform, "Title", info.title, UiTheme.tinySize, UiTheme.text, TextAlignmentOptions.Center);
            UiKit.Place(label.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 7f), new Vector2(cellWidth - 16f, 36f));
        }
    }
}
