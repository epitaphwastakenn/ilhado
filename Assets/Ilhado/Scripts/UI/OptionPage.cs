using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class OptionRow
    {
        public RectTransform rect;
        public Image back;
        public Image stripe;
        public TextMeshProUGUI label;
        public RectTransform control;
        public string help = string.Empty;
        public bool lit;
        public bool plain;
        public float flash;

        public void Paint()
        {
            if (plain)
            {
                stripe.enabled = false;
                return;
            }
            Color rest = lit ? UiTheme.rowHover : UiTheme.row;
            back.color = flash > 0f ? Color.Lerp(rest, new Color(UiTheme.good.r, UiTheme.good.g, UiTheme.good.b, 0.35f), flash) : rest;
            stripe.enabled = lit;
        }

        public void Light(bool value)
        {
            if (lit == value) return;
            lit = value;
            Paint();
        }
    }

    public class OptionPage
    {
        public const float rowHeight = 48f;
        public const float rowGap = 5f;
        public const float controlWidth = 440f;
        const int fade = 18;

        public readonly List<OptionRow> rows = new List<OptionRow>();
        public Action<OptionRow, bool> pointed;
        public RectTransform content;
        public ScrollRect scroll;
        RectTransform lastSection;
        float bottom;

        public RectTransform rect => (RectTransform)scroll.transform;
        public bool isShown => scroll.gameObject.activeSelf;

        public static OptionPage Create(Transform parent, string name)
        {
            var page = new OptionPage();
            page.scroll = UiCoreStyle.ScrollArea(parent, name, out page.content);
            UiKit.Stretch(page.rect);
            var mask = page.scroll.viewport.GetComponent<RectMask2D>();
            mask.softness = new Vector2Int(0, fade);
            mask.padding = new Vector4(0f, 0f, 0f, -fade);
            page.scroll.gameObject.SetActive(false);
            return page;
        }

        public void Show(bool visible)
        {
            if (isShown == visible) return;
            scroll.gameObject.SetActive(visible);
            if (visible) scroll.verticalNormalizedPosition = 1f;
        }

        public void Section(string title)
        {
            if (bottom > 0f) bottom += UiTheme.gap;
            TextMeshProUGUI label = UiCoreStyle.SectionText(content, "Section", title);
            RectTransform line = Place(label.rectTransform, 24f);
            line.offsetMin += new Vector2(2f, 0f);
            lastSection = line;
            bottom += 24f + UiTheme.gapSmall;
        }

        public TextMeshProUGUI SectionNote()
        {
            TextMeshProUGUI note = UiCoreStyle.Line(UiKit.Label(lastSection, "Note", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.BottomRight));
            UiKit.Stretch(note.rectTransform);
            return note;
        }

        public OptionRow Wide(float height, string help)
        {
            OptionRow row = Row(string.Empty, help);
            row.rect.sizeDelta = new Vector2(0f, height);
            row.back.color = Color.clear;
            row.plain = true;
            UiKit.Stretch(row.control);
            bottom += height - rowHeight;
            content.sizeDelta = new Vector2(0f, bottom + fade);
            return row;
        }

        public OptionRow Row(string label, string help = "")
        {
            var row = new OptionRow { help = help };
            row.back = UiKit.Panel(content, label, UiTheme.row);
            row.rect = Place(row.back.rectTransform, rowHeight);
            row.stripe = UiKit.Panel(row.rect, "Stripe", UiTheme.accent, false);
            UiCoreStyle.LeftStripe(row.stripe.rectTransform, 3f);
            row.label = UiCoreStyle.Line(UiKit.Label(row.rect, "Label", label, UiTheme.bodySize, UiTheme.text));
            UiKit.Stretch(row.label.rectTransform, 18f, controlWidth + 20f, 0f, 0f);
            row.control = UiKit.CreateRect("Control", row.rect);
            row.control.anchorMin = new Vector2(1f, 0f);
            row.control.anchorMax = Vector2.one;
            row.control.pivot = new Vector2(1f, 0.5f);
            row.control.anchoredPosition = new Vector2(-10f, 0f);
            row.control.sizeDelta = new Vector2(controlWidth, 0f);
            InventoryHover hover = InventoryHover.Attach(row.rect.gameObject, rows.Count);
            hover.entered = (source, eventData) => pointed?.Invoke(row, true);
            hover.exited = source => pointed?.Invoke(row, false);
            row.Paint();
            rows.Add(row);
            bottom += rowHeight + rowGap;
            content.sizeDelta = new Vector2(0f, bottom + fade);
            return row;
        }

        RectTransform Place(RectTransform rect, float height)
        {
            UiCoreStyle.Top(rect, height);
            rect.anchoredPosition = new Vector2(0f, -bottom);
            return rect;
        }

        public MenuSlider Slider(string label, string help, Vector2 range, Action<float> changed) => MenuWidgets.SliderIn(Row(label, help).control, range, changed);

        public MenuToggle Toggle(string label, string help, Action<bool> changed) => MenuWidgets.ToggleIn(Row(label, help).control, changed);

        public MenuChoice Choice(string label, string help, string[] names, Action<int> changed) => MenuWidgets.ChoiceIn(Row(label, help).control, names, changed, controlWidth);

        public MenuSelector Selector(string label, string help, Action<int> step) => MenuWidgets.SelectorIn(Row(label, help).control, step);

        public OptionRow RowOf(Transform target)
        {
            if (target == null || !target.IsChildOf(content)) return null;
            for (int i = 0; i < rows.Count; i++) if (target.IsChildOf(rows[i].rect)) return rows[i];
            return null;
        }
    }
}
