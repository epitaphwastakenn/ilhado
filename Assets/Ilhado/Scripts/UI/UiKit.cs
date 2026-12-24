using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class UiKit
    {
        const float finest = 0.04f;
        const float finestFill = 0.0007f;

        static Sprite cachedWhite;

        public static TMP_FontAsset font;

        public static Sprite whiteSprite
        {
            get
            {
                if (cachedWhite == null) cachedWhite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 100f);
                return cachedWhite;
            }
        }

        public static Canvas CreateCanvas(string name, int sortingOrder, Transform parent = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = Layers.ui;
            if (parent != null) go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = UiTheme.referenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = Layers.ui;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        public static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static void Move(RectTransform rect, ref Vector2 shown, Vector2 wanted)
        {
            if (Mathf.Abs(shown.x - wanted.x) < finest && Mathf.Abs(shown.y - wanted.y) < finest) return;
            shown = wanted;
            rect.anchoredPosition = wanted;
        }

        public static void Fill(Image image, float amount)
        {
            float now = image.fillAmount;
            if (now == amount || amount > 0f && amount < 1f && Mathf.Abs(now - amount) < finestFill) return;
            image.fillAmount = amount;
        }

        public static RectTransform Stretch(RectTransform rect, float left = 0f, float right = 0f, float top = 0f, float bottom = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
            return rect;
        }

        public static Image Panel(Transform parent, string name, Color color, bool raycast = true)
        {
            RectTransform rect = CreateRect(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = whiteSprite;
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        public static float Crisp(float thickness)
        {
            float scale = Mathf.Sqrt(Screen.width / UiTheme.referenceResolution.x * Screen.height / UiTheme.referenceResolution.y);
            return Mathf.Max(thickness, 1.02f / Mathf.Clamp(scale, 0.5f, 1.02f));
        }

        public static void Outline(RectTransform rect, Color color, float thickness = 2f)
        {
            thickness = Crisp(thickness);
            Edge(rect, "OutlineTop", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, thickness), color);
            Edge(rect, "OutlineBottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, thickness), color);
            Edge(rect, "OutlineLeft", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(thickness, 0f), color);
            Edge(rect, "OutlineRight", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(thickness, 0f), color);
        }

        static void Edge(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 size, Color color)
        {
            Image image = Panel(parent, name, color, false);
            RectTransform rect = image.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
        }

        public static TextMeshProUGUI Label(Transform parent, string name, string text, float size, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Left)
        {
            RectTransform rect = CreateRect(name, parent);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) label.font = font;
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = alignment;
            label.textWrappingMode = TextWrappingModes.Normal;
            label.overflowMode = TextOverflowModes.Overflow;
            label.raycastTarget = false;
            return label;
        }

        public static Button Button(Transform parent, string name, string label, UnityAction onClick, float fontSize = UiTheme.bodySize)
        {
            Image image = Panel(parent, name, Color.white);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = UiTheme.button;
            colors.highlightedColor = UiTheme.buttonHover;
            colors.selectedColor = UiTheme.buttonHover;
            colors.pressedColor = UiTheme.buttonPressed;
            colors.disabledColor = UiTheme.buttonDisabled;
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.06f;
            button.colors = colors;
            var navigation = new Navigation { mode = Navigation.Mode.Automatic };
            button.navigation = navigation;
            TextMeshProUGUI text = Label(image.transform, "Label", label, fontSize, UiTheme.text, TextAlignmentOptions.Center);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            Stretch(text.rectTransform, 8f, 8f, 2f, 2f);
            if (onClick != null) button.onClick.AddListener(onClick);
            return button;
        }

        public static TMP_InputField InputField(Transform parent, string name, string placeholder, float fontSize = UiTheme.bodySize)
        {
            GameObject go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            go.name = name;
            go.layer = Layers.ui;
            go.transform.SetParent(parent, false);
            foreach (Transform child in go.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = Layers.ui;
            var field = go.GetComponent<TMP_InputField>();
            var background = go.GetComponent<Image>();
            background.sprite = whiteSprite;
            background.type = Image.Type.Simple;
            background.color = Color.white;
            ColorBlock colors = field.colors;
            colors.normalColor = UiTheme.slot;
            colors.highlightedColor = UiTheme.slotHover;
            colors.selectedColor = UiTheme.slotHover;
            colors.pressedColor = UiTheme.slotHover;
            colors.disabledColor = UiTheme.buttonDisabled;
            field.colors = colors;
            var text = (TextMeshProUGUI)field.textComponent;
            if (font != null) text.font = font;
            text.fontSize = fontSize;
            text.color = UiTheme.text;
            text.alignment = TextAlignmentOptions.Left;
            var hint = (TextMeshProUGUI)field.placeholder;
            if (font != null) hint.font = font;
            hint.text = placeholder;
            hint.fontSize = fontSize;
            hint.fontStyle = FontStyles.Italic;
            hint.color = UiTheme.textDim;
            hint.alignment = TextAlignmentOptions.Left;
            field.fontAsset = text.font;
            field.pointSize = fontSize;
            field.caretColor = UiTheme.accent;
            field.customCaretColor = true;
            field.selectionColor = new Color(UiTheme.accent.r, UiTheme.accent.g, UiTheme.accent.b, 0.35f);
            return field;
        }

        public static RectTransform ScrollList(Transform parent, string name, out ScrollRect scroll, float spacing = 4f)
        {
            scroll = UiCoreStyle.ScrollArea(parent, name, out RectTransform content);
            scroll.GetComponent<Image>().color = UiTheme.panelInset;
            Stretch(scroll.viewport, 6f, UiCoreStyle.scrollbarSpace, 6f, 6f);
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return content;
        }

        public static Image Bar(Transform parent, string name, Color fill, out Image fillImage)
        {
            Image background = Panel(parent, name, UiTheme.barBackground, false);
            fillImage = Panel(background.transform, "Fill", fill, false);
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImage.fillAmount = 1f;
            Stretch(fillImage.rectTransform, 2f, 2f, 2f, 2f);
            return background;
        }

        public static Image Icon(Transform parent, string name, Sprite sprite)
        {
            RectTransform rect = CreateRect(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite != null ? sprite : whiteSprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        public static void SetActive(Component component, bool active)
        {
            if (component != null && component.gameObject.activeSelf != active) component.gameObject.SetActive(active);
        }

        public static string Colored(string text, Color color) => "<color=#" + ColorUtility.ToHtmlStringRGBA(color) + ">" + text + "</color>";
    }
}
