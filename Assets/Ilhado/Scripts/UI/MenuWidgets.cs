using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public interface IMenuFocus
    {
        void FocusDefault();
    }

    public class MenuSelector
    {
        public RectTransform rect;
        public TextMeshProUGUI valueLabel;
        public Image swatch;
        public Button previous;
        public Button next;

        public void SetValue(string text)
        {
            if (valueLabel != null && valueLabel.text != text) valueLabel.text = text;
            UiKit.SetActive(swatch, false);
        }

        public void SetValue(string text, Color color)
        {
            if (valueLabel != null && valueLabel.text != text) valueLabel.text = text;
            if (swatch == null) return;
            UiKit.SetActive(swatch, true);
            swatch.color = color;
        }
    }

    public class MenuSlider
    {
        public RectTransform rect;
        public Slider slider;
        public TextMeshProUGUI valueLabel;

        public void SetValueText(string text)
        {
            if (valueLabel != null && valueLabel.text != text) valueLabel.text = text;
        }
    }

    public class MenuToggle
    {
        public RectTransform rect;
        public Button button;
        public TextMeshProUGUI caption;
        public bool value;
        public Action<bool> changed;

        public void Set(bool on)
        {
            value = on;
            if (caption == null) return;
            caption.text = on ? UiKit.Colored("●", UiTheme.good) + "  Ligado" : UiKit.Colored("○", UiTheme.textDim) + "  Desligado";
        }

        public void Flip()
        {
            Set(!value);
            changed?.Invoke(value);
        }
    }

    public static class MenuWidgets
    {
        public const float labelWidth = 230f;

        public static TextMeshProUGUI RowLabel(RectTransform row, string text)
        {
            TextMeshProUGUI label = UiCoreStyle.Line(UiKit.Label(row, "Label", text, UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Left));
            RectTransform labelRect = label.rectTransform;
            labelRect.anchorMin = new Vector2(0f, 0f);
            labelRect.anchorMax = new Vector2(0f, 1f);
            labelRect.pivot = new Vector2(0f, 0.5f);
            labelRect.anchoredPosition = Vector2.zero;
            labelRect.sizeDelta = new Vector2(labelWidth - 12f, 0f);
            return label;
        }

        public static RectTransform Row(Transform parent, string label, Vector2 position, float width)
        {
            RectTransform row = UiKit.CreateRect(label, parent);
            return UiCoreStyle.TopLeft(row, position.x, position.y, width, UiCoreStyle.rowHeight);
        }

        public static RectTransform ControlArea(RectTransform row)
        {
            RectTransform area = UiKit.CreateRect("Control", row);
            area.anchorMin = Vector2.zero;
            area.anchorMax = Vector2.one;
            area.pivot = new Vector2(0.5f, 0.5f);
            area.offsetMin = new Vector2(labelWidth, 0f);
            area.offsetMax = Vector2.zero;
            return area;
        }

        public static MenuSelector Selector(Transform parent, string label, Vector2 position, float width, Action<int> onStep)
        {
            RectTransform row = Row(parent, label, position, width);
            RowLabel(row, label);
            RectTransform area = ControlArea(row);
            var selector = new MenuSelector { rect = row };
            selector.previous = UiCoreStyle.Button(area, "Previous", "◄", () => onStep?.Invoke(-1), UiTheme.smallSize);
            UiKit.Place((RectTransform)selector.previous.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(44f, 40f));
            selector.next = UiCoreStyle.Button(area, "Next", "►", () => onStep?.Invoke(1), UiTheme.smallSize);
            UiKit.Place((RectTransform)selector.next.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(44f, 40f));
            Image field = UiKit.Panel(area, "Value", UiTheme.slot, false);
            RectTransform fieldRect = field.rectTransform;
            fieldRect.anchorMin = new Vector2(0f, 0.5f);
            fieldRect.anchorMax = new Vector2(1f, 0.5f);
            fieldRect.pivot = new Vector2(0.5f, 0.5f);
            fieldRect.anchoredPosition = Vector2.zero;
            fieldRect.sizeDelta = new Vector2(-96f, 40f);
            selector.swatch = UiKit.Panel(fieldRect, "Swatch", Color.white, false);
            UiKit.Place(selector.swatch.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(22f, 22f));
            UiKit.Outline(selector.swatch.rectTransform, new Color(0f, 0f, 0f, 0.5f), 1f);
            selector.swatch.gameObject.SetActive(false);
            selector.valueLabel = UiCoreStyle.Line(UiKit.Label(fieldRect, "Text", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(selector.valueLabel.rectTransform, 36f, 36f, 0f, 0f);
            return selector;
        }

        public static MenuSlider Slider(Transform parent, string label, Vector2 position, float width, Vector2 range, Action<float> onChanged)
        {
            RectTransform row = Row(parent, label, position, width);
            RowLabel(row, label);
            RectTransform area = ControlArea(row);
            var result = new MenuSlider { rect = row };
            result.valueLabel = UiCoreStyle.Line(UiKit.Label(area, "Value", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Right));
            UiKit.Place(result.valueLabel.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(84f, 40f));
            RectTransform root = UiKit.CreateRect("Slider", area);
            root.anchorMin = new Vector2(0f, 0.5f);
            root.anchorMax = new Vector2(1f, 0.5f);
            root.pivot = new Vector2(0f, 0.5f);
            root.anchoredPosition = Vector2.zero;
            root.sizeDelta = new Vector2(-100f, 32f);
            Image hitArea = UiKit.Panel(root, "HitArea", new Color(0f, 0f, 0f, 0f));
            UiKit.Stretch(hitArea.rectTransform);
            Image track = UiKit.Panel(root, "Track", UiTheme.barBackground, false);
            RectTransform trackRect = track.rectTransform;
            trackRect.anchorMin = new Vector2(0f, 0.5f);
            trackRect.anchorMax = new Vector2(1f, 0.5f);
            trackRect.pivot = new Vector2(0.5f, 0.5f);
            trackRect.anchoredPosition = Vector2.zero;
            trackRect.sizeDelta = new Vector2(0f, 8f);
            UiKit.Outline(trackRect, UiTheme.border, 1f);
            RectTransform fillArea = UiKit.CreateRect("FillArea", root);
            fillArea.anchorMin = new Vector2(0f, 0.5f);
            fillArea.anchorMax = new Vector2(1f, 0.5f);
            fillArea.pivot = new Vector2(0.5f, 0.5f);
            fillArea.anchoredPosition = new Vector2(-6f, 0f);
            fillArea.sizeDelta = new Vector2(-12f, 8f);
            Image fill = UiKit.Panel(fillArea, "Fill", UiTheme.accent, false);
            fill.rectTransform.sizeDelta = new Vector2(12f, 0f);
            RectTransform handleArea = UiKit.CreateRect("HandleArea", root);
            UiKit.Stretch(handleArea, 8f, 8f, 0f, 0f);
            Image handle = UiKit.Panel(handleArea, "Handle", Color.white);
            handle.sprite = UiCoreStyle.circleSprite;
            handle.rectTransform.sizeDelta = new Vector2(22f, 0f);
            handle.preserveAspect = true;
            Slider slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = range.x;
            slider.maxValue = range.y;
            ColorBlock colors = slider.colors;
            colors.normalColor = new Color(0.86f, 0.87f, 0.9f, 1f);
            colors.highlightedColor = UiTheme.accent;
            colors.selectedColor = UiTheme.accent;
            colors.pressedColor = new Color(1f, 0.85f, 0.45f, 1f);
            colors.disabledColor = UiTheme.buttonDisabled;
            colors.fadeDuration = 0.06f;
            slider.colors = colors;
            slider.navigation = new Navigation { mode = Navigation.Mode.Automatic };
            if (onChanged != null) slider.onValueChanged.AddListener(value => onChanged(value));
            result.slider = slider;
            return result;
        }

        public static MenuToggle Toggle(Transform parent, string label, Vector2 position, float width, Action<bool> onChanged)
        {
            RectTransform row = Row(parent, label, position, width);
            RowLabel(row, label);
            RectTransform area = ControlArea(row);
            var toggle = new MenuToggle { rect = row, changed = onChanged };
            toggle.button = UiCoreStyle.Button(area, "Toggle", string.Empty, toggle.Flip);
            RectTransform buttonRect = (RectTransform)toggle.button.transform;
            buttonRect.anchorMin = new Vector2(0f, 0.5f);
            buttonRect.anchorMax = new Vector2(1f, 0.5f);
            buttonRect.pivot = new Vector2(0.5f, 0.5f);
            buttonRect.anchoredPosition = Vector2.zero;
            buttonRect.sizeDelta = new Vector2(0f, 40f);
            toggle.caption = UiCoreStyle.Caption(toggle.button);
            toggle.Set(false);
            return toggle;
        }

        public static TMP_InputField Field(Transform parent, string label, string placeholder, Vector2 position, float width)
        {
            RectTransform row = Row(parent, label, position, width);
            RowLabel(row, label);
            RectTransform area = ControlArea(row);
            TMP_InputField field = UiKit.InputField(area, "Input", placeholder);
            var fieldRect = (RectTransform)field.transform;
            fieldRect.anchorMin = new Vector2(0f, 0.5f);
            fieldRect.anchorMax = new Vector2(1f, 0.5f);
            fieldRect.pivot = new Vector2(0.5f, 0.5f);
            fieldRect.anchoredPosition = Vector2.zero;
            fieldRect.sizeDelta = new Vector2(0f, 40f);
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.richText = false;
            return field;
        }
    }
}
