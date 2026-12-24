using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Ilhado
{
    public static partial class UiCoreStyle
    {
        const float shadowReach = 22f;

        public static RectTransform Window(Transform parent, string name, string title, Vector2 size, out RectTransform body, out TextMeshProUGUI titleLabel)
        {
            RectTransform rect = Frame(parent, name, size);
            titleLabel = Header(rect, title);
            body = UiKit.CreateRect("Body", rect);
            UiKit.Stretch(body, UiTheme.gapLarge, UiTheme.gapLarge, headerHeight + UiTheme.gapLarge, UiTheme.gapLarge);
            return rect;
        }

        public static RectTransform Frame(Transform parent, string name, Vector2 size)
        {
            RectTransform rect = UiKit.CreateRect(name, parent);
            var middle = new Vector2(0.5f, 0.5f);
            UiKit.Place(rect, middle, middle, Vector2.zero, size);
            Image shade = UiKit.Panel(rect, "Shadow", new Color(1f, 1f, 1f, 0.55f), false);
            shade.sprite = shadowSprite;
            shade.type = Image.Type.Sliced;
            UiKit.Stretch(shade.rectTransform, -shadowReach, -shadowReach, -shadowReach + 6f, -shadowReach - 6f);
            Image back = UiKit.Panel(rect, "Back", UiTheme.panelSolid);
            UiKit.Stretch(back.rectTransform);
            UiKit.Outline(rect, UiTheme.border);
            return rect;
        }

        public static TextMeshProUGUI Header(RectTransform parent, string title, float height = headerHeight, float size = UiTheme.headerSize)
        {
            Image bar = UiKit.Panel(parent, "Header", UiTheme.panelHeader, false);
            RectTransform rect = Top(bar.rectTransform, height);
            Bottom(UiKit.Panel(rect, "Accent", UiTheme.accent, false).rectTransform, 2f);
            TextMeshProUGUI label = Line(UiKit.Label(rect, "Title", title, size, UiTheme.text, TextAlignmentOptions.Left));
            label.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            label.characterSpacing = 3f;
            UiKit.Stretch(label.rectTransform, UiTheme.gapLarge, UiTheme.gapLarge, 0f, 2f);
            return label;
        }

        public static TextMeshProUGUI HeaderNote(RectTransform header, string text, Color color, float right = UiTheme.gapLarge)
        {
            TextMeshProUGUI label = Line(UiKit.Label(header, "Note", text, UiTheme.smallSize, color, TextAlignmentOptions.Right));
            UiKit.Stretch(label.rectTransform, UiTheme.gapLarge, right, 0f, 2f);
            return label;
        }

        public static Button CloseButton(RectTransform header, UnityAction onClick)
        {
            Button button = IconButton(header, "Close", UiIcon.Close, onClick, 18f);
            Paint(button, Color.clear, UiTheme.rowHover);
            var right = new Vector2(1f, 0.5f);
            UiKit.Place((RectTransform)button.transform, right, right, new Vector2(-4f, 1f), new Vector2(UiTheme.buttonHeight, UiTheme.buttonHeight));
            return button;
        }

        public static RectTransform Top(RectTransform rect, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, height);
            return rect;
        }

        public static RectTransform Bottom(RectTransform rect, float height)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, height);
            return rect;
        }

        public static RectTransform LeftStripe(RectTransform rect, float width)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(width, 0f);
            return rect;
        }

        public static RectTransform Section(Transform parent, string name, string title, float top, float width)
        {
            TextMeshProUGUI label = SectionText(parent, name, title);
            RectTransform rect = TopLeft(label.rectTransform, 0f, top, width, 24f);
            Image line = UiKit.Panel(rect, "Line", UiTheme.border, false);
            RectTransform lineRect = Bottom(line.rectTransform, 1f);
            lineRect.pivot = new Vector2(0.5f, 1f);
            lineRect.anchoredPosition = new Vector2(0f, -3f);
            return rect;
        }

        public static void Backdrop(Transform parent)
        {
            UiKit.Stretch(UiKit.Panel(parent, "Background", new Color(0.075f, 0.086f, 0.102f, 1f)).rectTransform);
            Image edge = UiKit.Panel(parent, "Edge", new Color(0f, 0f, 0f, 0.8f), false);
            edge.sprite = radialSprite;
            UiKit.Stretch(edge.rectTransform);
        }

        public static TextMeshProUGUI SectionText(Transform parent, string name, string title)
        {
            TextMeshProUGUI label = Line(UiKit.Label(parent, name, title, UiTheme.sectionSize, UiTheme.accent, TextAlignmentOptions.BottomLeft));
            label.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            label.characterSpacing = 4f;
            return label;
        }

        public static Button IconButton(Transform parent, string name, UiIcon icon, UnityAction onClick, float iconSize)
        {
            Button button = Button(parent, name, string.Empty, onClick);
            Image image = UiKit.Icon(button.transform, "Icon", UiIcons.Get(icon));
            image.color = UiTheme.text;
            var middle = new Vector2(0.5f, 0.5f);
            UiKit.Place(image.rectTransform, middle, middle, Vector2.zero, new Vector2(iconSize, iconSize));
            var fx = button.GetComponent<MenuButtonFx>();
            fx.accentWidth = 0f;
            fx.icon = image;
            return button;
        }

        public static void Paint(Button button, Color normal, Color hover)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = normal;
            colors.highlightedColor = hover;
            colors.selectedColor = hover;
            button.colors = colors;
        }

        public static ScrollRect ScrollArea(Transform parent, string name, out RectTransform content)
        {
            Image frame = UiKit.Panel(parent, name, Color.clear);
            var scroll = frame.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;
            scroll.inertia = true;
            scroll.decelerationRate = 0.08f;
            RectTransform viewport = UiKit.CreateRect("Viewport", frame.transform);
            UiKit.Stretch(viewport, 0f, scrollbarSpace, 0f, 0f);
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

        public const float scrollbarSpace = 14f;

        static Scrollbar CreateScrollbar(RectTransform parent)
        {
            Image track = UiKit.Panel(parent, "Scrollbar", new Color(0f, 0f, 0f, 0.35f));
            RectTransform rect = track.rectTransform;
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(1f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(6f, 0f);
            RectTransform area = UiKit.CreateRect("Area", rect);
            UiKit.Stretch(area);
            Image handle = UiKit.Panel(area, "Handle", Color.white);
            UiKit.Stretch(handle.rectTransform);
            var bar = track.gameObject.AddComponent<Scrollbar>();
            bar.handleRect = handle.rectTransform;
            bar.targetGraphic = handle;
            bar.direction = Scrollbar.Direction.BottomToTop;
            ColorBlock colors = bar.colors;
            colors.normalColor = new Color(1f, 1f, 1f, 0.28f);
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.5f);
            colors.selectedColor = colors.normalColor;
            colors.pressedColor = UiTheme.accent;
            colors.fadeDuration = 0.06f;
            bar.colors = colors;
            bar.navigation = new Navigation { mode = Navigation.Mode.None };
            return bar;
        }

        public static void Reveal(ScrollRect scroll, RectTransform item, float space = 8f)
        {
            RectTransform content = scroll.content;
            float room = scroll.viewport.rect.height;
            float overflow = content.rect.height - room;
            if (overflow <= 1f) return;
            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(content, item);
            float top = -bounds.max.y - space;
            float bottom = -bounds.min.y + space;
            float offset = content.anchoredPosition.y;
            if (top < offset) offset = top;
            else if (bottom > offset + room) offset = bottom - room;
            else return;
            scroll.StopMovement();
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, Mathf.Clamp(offset, 0f, overflow));
        }
    }

    public class UiSwitch
    {
        public RectTransform rect;
        public Image track;
        public RectTransform knob;

        public static UiSwitch Create(Transform parent)
        {
            var view = new UiSwitch { track = UiKit.Panel(parent, "Switch", UiTheme.switchOff, false) };
            view.rect = view.track.rectTransform;
            var right = new Vector2(1f, 0.5f);
            UiKit.Place(view.rect, right, right, new Vector2(-12f, 0f), new Vector2(46f, 22f));
            view.knob = UiKit.Panel(view.rect, "Knob", UiTheme.text, false).rectTransform;
            view.Set(false);
            return view;
        }

        public void Set(bool on)
        {
            track.color = on ? UiTheme.switchOn : UiTheme.switchOff;
            var side = new Vector2(on ? 1f : 0f, 0.5f);
            UiKit.Place(knob, side, side, new Vector2(on ? -3f : 3f, 0f), new Vector2(18f, 16f));
        }
    }

    public class UiListButton
    {
        public Button button;
        public RectTransform rect;
        public Image stripe;
        public Image icon;
        public TextMeshProUGUI label;
        public TextMeshProUGUI note;
        bool painted;
        bool lit;

        public static UiListButton Create(Transform parent, string name, string text, UnityAction onClick, float iconSize = 24f)
        {
            var view = new UiListButton { button = UiKit.Button(parent, name, text, onClick) };
            view.rect = (RectTransform)view.button.transform;
            view.label = UiCoreStyle.Line(UiCoreStyle.Caption(view.button));
            view.label.alignment = TextAlignmentOptions.Left;
            UiKit.Stretch(view.label.rectTransform, 52f, 14f, 0f, 0f);
            view.stripe = UiKit.Panel(view.rect, "Stripe", UiTheme.accent, false);
            UiCoreStyle.LeftStripe(view.stripe.rectTransform, 4f);
            view.icon = UiKit.Icon(view.rect, "Icon", null);
            UiKit.Place(view.icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(29f, 0f), new Vector2(iconSize, iconSize));
            view.note = UiCoreStyle.Line(UiKit.Label(view.rect, "Note", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right));
            UiKit.Stretch(view.note.rectTransform, 100f, 12f, 0f, 0f);
            view.button.gameObject.AddComponent<MenuButtonFx>().Setup(view.button, null, 0f);
            view.Paint(false);
            return view;
        }

        public void Paint(bool selected)
        {
            if (painted && lit == selected) return;
            painted = true;
            lit = selected;
            stripe.enabled = selected;
            UiCoreStyle.Paint(button, selected ? UiTheme.rowSelected : UiTheme.row, selected ? UiTheme.rowSelectedHover : UiTheme.rowHover);
            label.color = selected ? UiTheme.accent : UiTheme.text;
        }
    }

    public class UiCoins
    {
        const float height = 34f;

        public RectTransform rect;
        Image icon;
        TextMeshProUGUI label;
        ushort item;
        int shown = -1;

        public int amount { get; private set; }

        public static UiCoins Create(Transform parent)
        {
            var view = new UiCoins { rect = UiKit.CreateRect("Coins", parent) };
            view.rect.sizeDelta = new Vector2(180f, height);
            view.label = UiCoreStyle.Line(UiKit.Label(view.rect, "Amount", string.Empty, UiTheme.bodySize, InventoryUi.coinColor, TextAlignmentOptions.Right));
            view.label.fontStyle = FontStyles.Bold;
            UiKit.Stretch(view.label.rectTransform);
            view.icon = UiKit.Icon(view.rect, "Icon", null);
            view.icon.enabled = false;
            return view;
        }

        public void Refresh()
        {
            if (item == 0 && Game.items != null)
            {
                item = Game.items.IndexOf("coin");
                ItemDefinition definition = Game.items.Get(item);
                icon.sprite = definition != null ? definition.icon : null;
                icon.enabled = icon.sprite != null;
            }
            amount = item != 0 ? InventoryBridge.Count(InventoryBridge.LocalInventory(), item) : 0;
            if (amount == shown) return;
            shown = amount;
            label.text = InventoryUi.Thousands(amount);
            var right = new Vector2(1f, 0.5f);
            UiKit.Place(icon.rectTransform, right, right, new Vector2(-UiCoreStyle.Measure(label, label.text).x - 8f, 1f), new Vector2(height, height));
        }
    }

    [NoAutoStaticsCleanup]
    public class UiHints
    {
        class Entry
        {
            public RectTransform rect;
            public Image cap;
            public TextMeshProUGUI key;
            public TextMeshProUGUI text;
            public bool folded;
        }

        const float capHeight = 26f;
        const float space = 28f;

        static readonly Regex tags = new Regex("<[^>]*>");

        readonly List<Entry> entries = new List<Entry>();
        readonly List<string> shown = new List<string>();
        RectTransform rect;
        Color tone;
        float align;

        public RectTransform rectTransform => rect;
        public float width { get; private set; }

        public static UiHints Create(Transform parent, float alignment = 0.5f, Color? words = null)
        {
            var hints = new UiHints { rect = UiKit.CreateRect("Hints", parent), align = alignment, tone = words ?? UiTheme.textDim };
            UiCoreStyle.Bottom(hints.rect, capHeight);
            return hints;
        }

        public static void Read(string text, List<string> pairs)
        {
            pairs.Clear();
            foreach (string part in tags.Replace(text, string.Empty).Split(new[] { "   " }, StringSplitOptions.RemoveEmptyEntries))
            {
                string words = part.Trim();
                int close = words.StartsWith("[") ? words.IndexOf(']', Mathf.Min(2, words.Length)) : -1;
                pairs.Add(close > 1 ? words.Substring(1, close - 1) : string.Empty);
                pairs.Add(words.Substring(close + 1).Trim());
            }
        }

        public void Set(params string[] pairs) => Set((IReadOnlyList<string>)pairs);

        public void Set(IReadOnlyList<string> pairs)
        {
            bool same = shown.Count == pairs.Count;
            for (int i = 0; same && i < pairs.Count; i++) same = shown[i] == pairs[i];
            if (same) return;
            shown.Clear();
            shown.AddRange(pairs);
            int count = pairs.Count / 2;
            while (entries.Count < count) entries.Add(CreateEntry());
            float total = -space;
            for (int i = 0; i < entries.Count; i++)
            {
                Entry entry = entries[i];
                UiKit.SetActive(entry.rect, i < count);
                if (i >= count) continue;
                entry.key.text = pairs[i * 2];
                entry.text.text = pairs[i * 2 + 1];
                bool keyed = pairs[i * 2].Length > 0;
                UiKit.SetActive(entry.cap, keyed);
                float cap = keyed ? Mathf.Max(capHeight, UiCoreStyle.Measure(entry.key, pairs[i * 2]).x + 16f) + 8f : 0f;
                float words = UiCoreStyle.Measure(entry.text, pairs[i * 2 + 1]).x + 2f;
                entry.cap.rectTransform.sizeDelta = new Vector2(cap - 8f, capHeight);
                entry.text.rectTransform.anchoredPosition = new Vector2(cap, 0f);
                entry.text.rectTransform.sizeDelta = new Vector2(words, capHeight);
                entry.rect.sizeDelta = new Vector2(cap + words, capHeight);
                total += entry.rect.sizeDelta.x + space;
            }
            width = Mathf.Max(0f, total);
            float x = -total * align;
            for (int i = 0; i < count; i++)
            {
                RectTransform item = entries[i].rect;
                UiKit.Place(item, new Vector2(align, 0.5f), new Vector2(0f, 0.5f), new Vector2(x, 0f), item.sizeDelta);
                x += item.sizeDelta.x + space;
            }
        }

        public float Fold(float room, float rowHeight, float gap)
        {
            float column = (room + gap) * 0.5f;
            float y = 0f;
            int count = shown.Count / 2;
            for (int i = 0; i < count; i++) entries[i].folded = false;
            for (int i = 0; i < count; i++)
            {
                if (entries[i].folded) continue;
                Lay(entries[i], 0f, y, room);
                float next = Mathf.Max(column, entries[i].rect.sizeDelta.x + gap);
                for (int k = i + 1; k < count; k++)
                {
                    if (entries[k].folded || next + entries[k].rect.sizeDelta.x > room + 1f) continue;
                    Lay(entries[k], next, y, room);
                    break;
                }
                y += rowHeight;
            }
            return y;
        }

        static void Lay(Entry entry, float x, float y, float room)
        {
            var corner = new Vector2(0f, 1f);
            entry.folded = true;
            UiKit.Place(entry.rect, corner, corner, new Vector2(x, -y), entry.rect.sizeDelta);
            float fit = Mathf.Min(1f, room / Mathf.Max(1f, entry.rect.sizeDelta.x));
            entry.rect.localScale = new Vector3(fit, fit, 1f);
        }

        Entry CreateEntry()
        {
            var entry = new Entry { rect = UiKit.CreateRect("Hint", rect) };
            entry.cap = UiCoreStyle.KeyCap(entry.rect, out entry.key);
            var left = new Vector2(0f, 0.5f);
            UiKit.Place(entry.cap.rectTransform, left, left, Vector2.zero, new Vector2(capHeight, capHeight));
            entry.text = UiCoreStyle.Line(UiKit.Label(entry.rect, "Text", string.Empty, UiTheme.smallSize, tone));
            UiKit.Place(entry.text.rectTransform, left, left, Vector2.zero, new Vector2(10f, capHeight));
            return entry;
        }
    }

    public class UiPrompt
    {
        const float capHeight = 28f;

        public RectTransform rect;
        public Image frame;
        Image cap;
        TextMeshProUGUI key;
        TextMeshProUGUI words;
        string shownKey;
        string shownWords;
        float height;

        public string text => shownWords;
        public float width => rect.sizeDelta.x;

        public static UiPrompt Create(Transform parent, string name, float height = 42f)
        {
            Image back = UiKit.Panel(parent, name, InventoryUi.WithAlpha(UiTheme.panel, 0.9f), false);
            var prompt = new UiPrompt { rect = back.rectTransform, height = height, frame = InventoryUi.Frame(back.transform, UiTheme.border, 1f) };
            prompt.cap = UiCoreStyle.KeyCap(prompt.rect, out prompt.key, UiTheme.smallSize);
            prompt.key.color = UiTheme.accent;
            prompt.words = UiCoreStyle.Line(UiKit.Label(prompt.rect, "Text", string.Empty, UiTheme.bodySize, UiTheme.text));
            return prompt;
        }

        public void Set(string keyName, string sentence)
        {
            if (keyName == shownKey && sentence == shownWords) return;
            shownKey = keyName;
            shownWords = sentence;
            bool keyed = !string.IsNullOrEmpty(keyName);
            UiKit.SetActive(cap, keyed);
            float left = keyed ? 7f : 16f;
            var side = new Vector2(0f, 0.5f);
            if (keyed)
            {
                key.text = keyName;
                float capWidth = Mathf.Max(capHeight, UiCoreStyle.Measure(key, keyName).x + 16f);
                UiKit.Place(cap.rectTransform, side, side, new Vector2(left, 0f), new Vector2(capWidth, capHeight));
                left += capWidth + 10f;
            }
            words.text = sentence;
            float room = UiCoreStyle.Measure(words, sentence).x + 2f;
            UiKit.Place(words.rectTransform, side, side, new Vector2(left, 0f), new Vector2(room, height));
            rect.sizeDelta = new Vector2(left + room + 14f, height);
        }

        public void SetSentence(string sentence)
        {
            int close = sentence.Length > 2 && sentence[0] == '[' ? sentence.IndexOf(']') : -1;
            if (close > 0 && close <= 18) Set(sentence.Substring(1, close - 1), sentence.Substring(close + 1).TrimStart());
            else Set(string.Empty, sentence);
        }
    }

    public static partial class UiCoreStyle
    {
        public static Image KeyCap(Transform parent, out TextMeshProUGUI label, float size = UiTheme.tinySize)
        {
            Image cap = UiKit.Panel(parent, "KeyCap", new Color(0.2f, 0.215f, 0.245f, 1f), false);
            UiKit.Outline(cap.rectTransform, new Color(1f, 1f, 1f, 0.16f), 1f);
            Bottom(UiKit.Panel(cap.rectTransform, "Base", new Color(0f, 0f, 0f, 0.35f), false).rectTransform, 3f);
            label = Line(UiKit.Label(cap.rectTransform, "Key", string.Empty, size, UiTheme.text, TextAlignmentOptions.Center));
            label.fontStyle = FontStyles.Bold;
            label.overflowMode = TextOverflowModes.Overflow;
            UiKit.Stretch(label.rectTransform, 0f, 0f, 0f, 2f);
            return cap;
        }
    }
}
