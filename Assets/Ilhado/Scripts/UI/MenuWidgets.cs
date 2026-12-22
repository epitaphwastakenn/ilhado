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
        public UiSwitch view;
        public TextMeshProUGUI caption;
        public bool value;
        public Action<bool> changed;

        public void Set(bool on)
        {
            value = on;
            if (view != null) view.Set(on);
            if (caption != null) caption.text = on ? "Ligado" : "Desligado";
        }

        public void Flip()
        {
            Set(!value);
            changed?.Invoke(value);
        }
    }

    public class MenuChoice
    {
        public RectTransform rect;
        public Button[] buttons;
        public int value = -1;
        public Action<int> changed;

        public void Set(int index)
        {
            value = index;
            for (int i = 0; i < buttons.Length; i++)
            {
                bool lit = i == index;
                UiCoreStyle.Paint(buttons[i], lit ? UiTheme.accentFill : Color.clear, lit ? UiTheme.accentFillHover : UiTheme.rowHover);
                UiCoreStyle.Caption(buttons[i]).fontStyle = lit ? FontStyles.Bold : FontStyles.Normal;
                buttons[i].GetComponent<MenuButtonFx>().SetColor(lit ? UiTheme.text : UiTheme.textDim);
            }
        }

        public void Pick(int index)
        {
            if (index == value) return;
            Set(index);
            changed?.Invoke(index);
        }
    }

    public static class MenuWidgets
    {
        public const float labelWidth = 230f;
        public const float controlHeight = 38f;
        const float segmentPadding = 24f;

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
            MenuSelector selector = SelectorIn(ControlArea(row), onStep);
            selector.rect = row;
            return selector;
        }

        public static MenuSelector SelectorIn(RectTransform area, Action<int> onStep)
        {
            var selector = new MenuSelector { rect = area };
            var left = new Vector2(0f, 0.5f);
            var right = new Vector2(1f, 0.5f);
            selector.previous = UiCoreStyle.IconButton(area, "Previous", UiIcon.Left, () => onStep?.Invoke(-1), 18f);
            UiKit.Place((RectTransform)selector.previous.transform, left, left, Vector2.zero, new Vector2(controlHeight, controlHeight));
            selector.next = UiCoreStyle.IconButton(area, "Next", UiIcon.Right, () => onStep?.Invoke(1), 18f);
            UiKit.Place((RectTransform)selector.next.transform, right, right, Vector2.zero, new Vector2(controlHeight, controlHeight));
            Image field = UiKit.Panel(area, "Value", UiTheme.slot, false);
            RectTransform fieldRect = CenterRow(field.rectTransform, controlHeight);
            fieldRect.sizeDelta = new Vector2(-(controlHeight + UiTheme.gapTiny) * 2f, controlHeight);
            selector.swatch = UiKit.Panel(fieldRect, "Swatch", Color.white, false);
            UiKit.Place(selector.swatch.rectTransform, left, left, new Vector2(10f, 0f), new Vector2(20f, 20f));
            UiKit.Outline(selector.swatch.rectTransform, new Color(0f, 0f, 0f, 0.5f), 1f);
            selector.swatch.gameObject.SetActive(false);
            selector.valueLabel = UiCoreStyle.Line(UiKit.Label(fieldRect, "Text", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(selector.valueLabel.rectTransform, 36f, 36f, 0f, 0f);
            return selector;
        }

        static RectTransform CenterRow(RectTransform rect, float height)
        {
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(1f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, height);
            return rect;
        }

        public static MenuSlider Slider(Transform parent, string label, Vector2 position, float width, Vector2 range, Action<float> onChanged)
        {
            RectTransform row = Row(parent, label, position, width);
            RowLabel(row, label);
            MenuSlider slider = SliderIn(ControlArea(row), range, onChanged);
            slider.rect = row;
            return slider;
        }

        public static MenuSlider SliderIn(RectTransform area, Vector2 range, Action<float> onChanged)
        {
            var result = new MenuSlider { rect = area };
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
            MenuToggle toggle = ToggleIn(ControlArea(row), onChanged);
            toggle.rect = row;
            return toggle;
        }

        public static MenuToggle ToggleIn(RectTransform area, Action<bool> onChanged)
        {
            var toggle = new MenuToggle { rect = area, changed = onChanged };
            toggle.button = UiCoreStyle.Button(area, "Toggle", string.Empty, toggle.Flip, UiTheme.smallSize);
            CenterRow((RectTransform)toggle.button.transform, controlHeight);
            toggle.caption = UiCoreStyle.Line(UiCoreStyle.Caption(toggle.button));
            toggle.caption.alignment = TextAlignmentOptions.Left;
            UiKit.Stretch(toggle.caption.rectTransform, 14f, 66f, 0f, 0f);
            toggle.view = UiSwitch.Create(toggle.button.transform);
            toggle.Set(false);
            return toggle;
        }

        public static MenuChoice ChoiceIn(RectTransform area, string[] names, Action<int> onChanged, float room = 0f, float height = controlHeight, float fontSize = UiTheme.smallSize)
        {
            Image field = UiKit.Panel(area, "Choice", UiTheme.barBackground, false);
            RectTransform fieldRect = CenterRow(field.rectTransform, height);
            var choice = new MenuChoice { rect = area, changed = onChanged, buttons = new Button[names.Length] };
            float[] shares = Shares(names, room, fontSize);
            float left = 0f;
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                Button button = UiCoreStyle.Button(fieldRect, "Option" + i, names[i], () => choice.Pick(index), fontSize);
                var rect = (RectTransform)button.transform;
                rect.anchorMin = new Vector2(left, 0f);
                rect.anchorMax = new Vector2(i == names.Length - 1 ? 1f : left + shares[i], 1f);
                rect.offsetMin = new Vector2(2f, 2f);
                rect.offsetMax = new Vector2(-2f, -2f);
                button.GetComponent<MenuButtonFx>().accentWidth = 0f;
                choice.buttons[i] = button;
                left += shares[i];
            }
            choice.Set(-1);
            return choice;
        }

        public static float WidthOf(string[] names, float fontSize = UiTheme.smallSize)
        {
            float total = 0f;
            foreach (string name in names) total += SegmentWidth(name, fontSize);
            return total;
        }

        static float SegmentWidth(string name, float fontSize) => UiCoreStyle.MeasureBold(name, fontSize).x + segmentPadding;

        static float[] Shares(string[] names, float room, float fontSize)
        {
            var shares = new float[names.Length];
            float total = 0f;
            float widest = 0f;
            for (int i = 0; i < names.Length; i++)
            {
                shares[i] = SegmentWidth(names[i], fontSize);
                total += shares[i];
                widest = Mathf.Max(widest, shares[i]);
            }
            bool even = room <= 0f || widest <= room / names.Length;
            float spare = Mathf.Max(0f, room - total) / names.Length;
            for (int i = 0; i < names.Length; i++) shares[i] = even ? 1f / names.Length : (shares[i] + spare) / Mathf.Max(room, total);
            return shares;
        }

        public static TMP_InputField Field(Transform parent, string label, string placeholder, Vector2 position, float width)
        {
            RectTransform row = Row(parent, label, position, width);
            RowLabel(row, label);
            RectTransform area = ControlArea(row);
            TMP_InputField field = UiKit.InputField(area, "Input", placeholder);
            var fieldRect = (RectTransform)field.transform;
            CenterRow(fieldRect, controlHeight);
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.richText = false;
            return field;
        }
    }
}
