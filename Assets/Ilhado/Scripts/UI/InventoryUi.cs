using System.Globalization;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class InventoryUi
    {
        public const float pitch = UiTheme.slotSize + UiTheme.slotSpacing;
        public const float headerHeight = 42f;
        public const float rowHeight = 76f;

        public static readonly Color coinColor = new Color(0.98f, 0.8f, 0.3f, 1f);
        public static readonly Color cellColor = new Color(0.155f, 0.175f, 0.205f, 1f);
        public static readonly Color dangerColor = new Color(1f, 0.36f, 0.3f, 1f);

        static Sprite cachedFrame;

        public static Sprite frameSprite
        {
            get
            {
                if (cachedFrame == null) cachedFrame = CreateFrame();
                return cachedFrame;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cachedFrame = null;
        }

        static Sprite CreateFrame()
        {
            const int size = 8;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "InventoryFrame";
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool edge = x < 2 || y < 2 || x >= size - 2 || y >= size - 2;
                    pixels[y * size + x] = new Color32(255, 255, 255, edge ? (byte)255 : (byte)0);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(2f, 2f, 2f, 2f));
        }

        public static RectTransform PrepareHost(UiScreen screen)
        {
            var host = screen.transform as RectTransform;
            if (host == null) host = screen.gameObject.AddComponent<RectTransform>();
            RectTransform container = screen.rect;
            if (container != null && container != host && host.parent != container) host.SetParent(container, false);
            screen.gameObject.layer = Layers.ui;
            UiKit.Stretch(host);
            return host;
        }

        public static Image Frame(Transform parent, Color color, float thickness = 2f)
        {
            Image image = UiKit.Panel(parent, "Moldura", color, false);
            image.sprite = frameSprite;
            image.type = Image.Type.Sliced;
            image.fillCenter = false;
            image.pixelsPerUnitMultiplier = 2f / Mathf.Max(0.5f, thickness);
            UiKit.Stretch(image.rectTransform);
            return image;
        }

        public static RectTransform Column(Transform parent, string name, float x, float width, float height)
        {
            Image panel = UiKit.Panel(parent, name, new Color(.087f, .103f, .123f, .934f));
            RectTransform rect = panel.rectTransform;
            UiKit.Place(rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, 0f), new Vector2(width, height));
            Frame(rect, UiTheme.border);
            return rect;
        }

        public static RectTransform Window(Transform parent, string name, Vector2 size)
        {
            Image panel = UiKit.Panel(parent, name, UiTheme.panel);
            RectTransform rect = panel.rectTransform;
            UiKit.Place(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
            Frame(rect, UiTheme.border);
            return rect;
        }

        public static TextMeshProUGUI Header(RectTransform parent, string title, float height = headerHeight)
        {
            Image bar = UiKit.Panel(parent, "Cabecalho", UiTheme.panelHeader, false);
            RectTransform rect = bar.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, height);
            Image line = UiKit.Panel(rect, "Linha", new Color(UiTheme.accent.r, UiTheme.accent.g, UiTheme.accent.b, 0.55f), false);
            line.rectTransform.anchorMin = new Vector2(0f, 0f);
            line.rectTransform.anchorMax = new Vector2(1f, 0f);
            line.rectTransform.pivot = new Vector2(0.5f, 0f);
            line.rectTransform.anchoredPosition = Vector2.zero;
            line.rectTransform.sizeDelta = new Vector2(0f, 2f);
            TextMeshProUGUI label = UiKit.Label(rect, "Titulo", title, UiTheme.bodySize, UiTheme.accent);
            label.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            label.characterSpacing = 2f;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(label.rectTransform, UiTheme.padding + 2f, UiTheme.padding, 0f, 0f);
            return label;
        }

        public static TextMeshProUGUI HeaderNote(RectTransform header, string text, Color color)
        {
            TextMeshProUGUI label = UiKit.Label(header, "Nota", text, UiTheme.smallSize, color, TextAlignmentOptions.Right);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(label.rectTransform, UiTheme.padding, UiTheme.padding + 2f, 0f, 0f);
            return label;
        }

        public static TextMeshProUGUI SectionLabel(Transform parent, string text, Vector2 position, float width)
        {
            TextMeshProUGUI label = UiKit.Label(parent, "Secao", text, UiTheme.tinySize, UiTheme.textDim);
            label.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            label.characterSpacing = 3f;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), position, new Vector2(width, 20f));
            return label;
        }

        public static TextMeshProUGUI Text(Transform parent, string text, float size, Color color, Vector2 position, Vector2 box)
        {
            TextMeshProUGUI label = UiKit.Label(parent, "Texto", text, size, color);
            UiKit.Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), position, box);
            return label;
        }

        public static Button SmallButton(Transform parent, string name, string text, UnityAction onClick, Vector2 position, Vector2 size)
        {
            Button button = UiKit.Button(parent, name, text, onClick, UiTheme.smallSize);
            UiKit.Place((RectTransform)button.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), position, size);
            return button;
        }

        public static TabButton Tab(Transform parent, string text, UnityAction onClick, float fontSize = UiTheme.smallSize)
        {
            Button button = UiKit.Button(parent, "Aba", text, onClick, fontSize);
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0f, 0f, 0f, 0f);
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.06f);
            colors.selectedColor = new Color(0f, 0f, 0f, 0f);
            colors.pressedColor = new Color(1f, 1f, 1f, 0.12f);
            button.colors = colors;
            var tab = new TabButton { button = button, rect = (RectTransform)button.transform };
            tab.label = button.GetComponentInChildren<TextMeshProUGUI>();
            tab.label.fontStyle = FontStyles.Bold;
            tab.underline = UiKit.Panel(tab.rect, "Sublinhado", UiTheme.accent, false);
            tab.underline.rectTransform.anchorMin = new Vector2(0f, 0f);
            tab.underline.rectTransform.anchorMax = new Vector2(1f, 0f);
            tab.underline.rectTransform.pivot = new Vector2(0.5f, 0f);
            tab.underline.rectTransform.anchoredPosition = Vector2.zero;
            tab.underline.rectTransform.sizeDelta = new Vector2(-8f, 3f);
            tab.SetSelected(false);
            return tab;
        }

        public static ScrollRect ScrollArea(Transform parent, string name, out RectTransform content)
        {
            Image frame = UiKit.Panel(parent, name, new Color(0f, 0f, 0f, 0.18f));
            var scroll = frame.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;
            scroll.inertia = true;
            scroll.decelerationRate = 0.08f;
            RectTransform viewport = UiKit.CreateRect("Viewport", frame.transform);
            UiKit.Stretch(viewport, 0f, 12f, 0f, 0f);
            viewport.gameObject.AddComponent<RectMask2D>();
            content = UiKit.CreateRect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.verticalScrollbar = CreateScrollbar(frame.rectTransform);
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            return scroll;
        }

        static Scrollbar CreateScrollbar(RectTransform parent)
        {
            Image track = UiKit.Panel(parent, "Barra", new Color(0f, 0f, 0f, 0.35f));
            RectTransform rect = track.rectTransform;
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(8f, 0f);
            RectTransform area = UiKit.CreateRect("Area", rect);
            UiKit.Stretch(area);
            Image handle = UiKit.Panel(area, "Alca", new Color(1f, 1f, 1f, 0.28f));
            UiKit.Stretch(handle.rectTransform);
            var bar = track.gameObject.AddComponent<Scrollbar>();
            bar.handleRect = handle.rectTransform;
            bar.targetGraphic = handle;
            bar.direction = Scrollbar.Direction.BottomToTop;
            ColorBlock colors = bar.colors;
            colors.highlightedColor = new Color(1f, 1f, 1f, 1f);
            colors.pressedColor = UiTheme.accent;
            bar.colors = colors;
            var navigation = new Navigation { mode = Navigation.Mode.None };
            bar.navigation = navigation;
            return bar;
        }

        public static void SetText(TMP_Text label, string text)
        {
            if (label != null && label.text != text) label.text = text;
        }

        public static void SetColor(Graphic graphic, Color color)
        {
            if (graphic != null && graphic.color != color) graphic.color = color;
        }

        public static void SetInteractable(Button button, bool interactable)
        {
            if (button != null && button.interactable != interactable) button.interactable = interactable;
        }

        public static string Initials(string name)
        {
            if (string.IsNullOrEmpty(name)) return "?";
            char first = '\0';
            char second = '\0';
            bool newWord = true;
            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                if (!char.IsLetterOrDigit(c))
                {
                    newWord = true;
                    continue;
                }
                if (first == '\0') first = c;
                else if (newWord && second == '\0') second = c;
                newWord = false;
            }
            if (first == '\0') return "?";
            if (second == '\0')
            {
                for (int i = 1; i < name.Length; i++)
                {
                    if (!char.IsLetterOrDigit(name[i])) continue;
                    return char.ToUpperInvariant(first).ToString() + char.ToLowerInvariant(name[i]);
                }
                return char.ToUpperInvariant(first).ToString();
            }
            return char.ToUpperInvariant(first).ToString() + char.ToUpperInvariant(second);
        }

        public static string Number(float value)
        {
            float rounded = Mathf.Round(value * 10f) / 10f;
            return rounded.ToString("0.#", CultureInfo.InvariantCulture).Replace('.', ',');
        }

        public static string Coins(int amount) => amount == 1 ? "1 moeda" : Thousands(amount) + " moedas";

        public static string Thousands(int value)
        {
            string digits = Mathf.Abs(value).ToString(CultureInfo.InvariantCulture);
            if (digits.Length <= 3) return value < 0 ? "-" + digits : digits;
            var builder = new System.Text.StringBuilder(digits.Length + 4);
            if (value < 0) builder.Append('-');
            for (int i = 0; i < digits.Length; i++)
            {
                if (i > 0 && (digits.Length - i) % 3 == 0) builder.Append('.');
                builder.Append(digits[i]);
            }
            return builder.ToString();
        }

        public static string Hex(Color color) => "#" + ColorUtility.ToHtmlStringRGBA(color);

        public static Color WithAlpha(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);

        public static Color Shade(Color color, float factor) => new Color(color.r * factor, color.g * factor, color.b * factor, color.a);

        public static Camera EventCamera(Component component)
        {
            Canvas canvas = component != null ? component.GetComponentInParent<Canvas>(true) : null;
            if (canvas == null) return null;
            Canvas rootCanvas = canvas.rootCanvas;
            return rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
        }

        public static bool ScreenToLocal(RectTransform rect, Vector2 screenPosition, Camera camera, out Vector2 local)
        {
            local = Vector2.zero;
            return rect != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPosition, camera, out local);
        }

        public static void PlacePopup(RectTransform popup, RectTransform layer, Vector2 local, Vector2 offset)
        {
            Rect bounds = layer.rect;
            Vector2 size = popup.sizeDelta;
            float x = local.x + offset.x;
            float y = local.y + offset.y;
            if (x + size.x > bounds.xMax - 8f) x = local.x - offset.x - size.x;
            if (x < bounds.xMin + 8f) x = bounds.xMin + 8f;
            if (y - size.y < bounds.yMin + 8f) y = bounds.yMin + 8f + size.y;
            if (y > bounds.yMax - 8f) y = bounds.yMax - 8f;
            popup.anchoredPosition = new Vector2(x, y);
        }

        public static void FitWindow(RectTransform window, RectTransform host, Vector2 size, float margin)
        {
            if (window == null || host == null) return;
            Rect bounds = host.rect;
            if (bounds.width <= 1f || bounds.height <= 1f) return;
            float scale = Mathf.Min(1f, (bounds.width - margin) / size.x, (bounds.height - margin) / size.y);
            scale = Mathf.Max(0.5f, scale);
            if (Mathf.Abs(window.localScale.x - scale) > 0.001f) window.localScale = new Vector3(scale, scale, 1f);
        }

        public class TabButton
        {
            public Button button;
            public RectTransform rect;
            public TextMeshProUGUI label;
            public Image underline;

            public void SetSelected(bool selected)
            {
                if (underline != null) underline.enabled = selected;
                if (label != null) label.color = selected ? UiTheme.accent : UiTheme.textDim;
            }

            public void SetVisible(bool visible)
            {
                if (rect != null && rect.gameObject.activeSelf != visible) rect.gameObject.SetActive(visible);
            }
        }

        public class ItemIcon
        {
            public RectTransform rect;
            Image background;
            Image picture;
            Image fallback;
            TextMeshProUGUI initials;
            Sprite shownSprite;
            string shownTitle;

            public static ItemIcon Create(Transform parent, string name, float size)
            {
                var icon = new ItemIcon();
                icon.background = UiKit.Panel(parent, name, UiTheme.slot, false);
                icon.rect = icon.background.rectTransform;
                icon.rect.sizeDelta = new Vector2(size, size);
                icon.fallback = UiKit.Panel(icon.rect, "Reserva", Color.gray, false);
                UiKit.Stretch(icon.fallback.rectTransform, size * 0.14f, size * 0.14f, size * 0.14f, size * 0.14f);
                icon.initials = UiKit.Label(icon.fallback.transform, "Iniciais", "", Mathf.Max(12f, size * 0.36f), Color.white, TextAlignmentOptions.Center);
                icon.initials.fontStyle = FontStyles.Bold;
                icon.initials.textWrappingMode = TextWrappingModes.NoWrap;
                UiKit.Stretch(icon.initials.rectTransform);
                icon.picture = UiKit.Icon(icon.rect, "Imagem", null);
                UiKit.Stretch(icon.picture.rectTransform, 3f, 3f, 3f, 3f);
                icon.picture.enabled = false;
                return icon;
            }

            public void Set(ItemDefinition definition)
            {
                if (definition == null)
                {
                    Show(null, "?", UiTheme.textDim);
                    return;
                }
                Show(definition.icon, definition.displayName, ItemRules.RarityColor(definition.rarity));
            }

            public void Show(Sprite sprite, string title, Color color)
            {
                bool hasSprite = sprite != null;
                if (picture.enabled != hasSprite) picture.enabled = hasSprite;
                if (fallback.enabled != !hasSprite) fallback.enabled = !hasSprite;
                if (initials.enabled != !hasSprite) initials.enabled = !hasSprite;
                if (hasSprite && shownSprite != sprite)
                {
                    picture.sprite = sprite;
                    shownSprite = sprite;
                }
                if (!hasSprite && shownTitle != title)
                {
                    initials.text = Initials(title);
                    shownTitle = title;
                }
                fallback.color = Shade(color, 0.42f);
                initials.color = Color.Lerp(color, Color.white, 0.55f);
                background.color = WithAlpha(Color.Lerp(UiTheme.slot, color, 0.16f), 0.92f);
            }

            public void SetVisible(bool visible)
            {
                if (rect != null && rect.gameObject.activeSelf != visible) rect.gameObject.SetActive(visible);
            }
        }
    }
}
