using System;
using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CreatorStyle
    {
        public static readonly Color page = new Color(0.07f, 0.08f, 0.096f, 1f);
        public static readonly Color thumb = new Color(0.26f, 0.3f, 0.355f, 1f);
        public static readonly Color thumbHover = new Color(0.35f, 0.4f, 0.47f, 1f);
        public static readonly Color thumbShade = new Color(0.07f, 0.08f, 0.1f, 0.72f);
        public static readonly Color cardChosen = new Color(0.29f, 0.225f, 0.1f, 0.98f);
        public static readonly Color picked = new Color(0.36f, 0.265f, 0.08f, 0.98f);
        public static readonly Color pickedHover = new Color(0.47f, 0.345f, 0.11f, 1f);
        public static readonly Color focusRing = new Color(1f, 1f, 1f, 0.42f);

        static Sprite glow;

        public static Sprite glowSprite
        {
            get
            {
                if (glow == null) glow = MakeGlow(128);
                return glow;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => glow = null;

        static Sprite MakeGlow(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "CreatorGlow", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var from = new Vector2((x + 0.5f - half) / half, (y + 0.5f - half) / half);
                    float near = Mathf.Clamp01(1f - from.magnitude);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(near * near * (3f - 2f * near) * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        public static void Paint(Button button, bool chosen)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = chosen ? picked : UiTheme.button;
            colors.highlightedColor = chosen ? pickedHover : UiTheme.buttonHover;
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
        }

        public static TextMeshProUGUI Caps(Transform parent, string name, string text, float size = UiTheme.smallSize)
        {
            TextMeshProUGUI label = UiCoreStyle.Line(UiKit.Label(parent, name, text, size, UiTheme.accent, TextAlignmentOptions.BottomLeft));
            label.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            label.characterSpacing = 3f;
            return label;
        }

        public static void FitText(TextMeshProUGUI label, float smallest, float largest)
        {
            label.enableAutoSizing = true;
            label.fontSizeMin = smallest;
            label.fontSizeMax = largest;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Ellipsis;
        }

        public static void Hover(Button button)
        {
            if (button == null || !button.IsInteractable() || UiCoreStyle.IsEditingText()) return;
            EventSystem system = EventSystem.current;
            if (system == null || system.currentSelectedGameObject == button.gameObject) return;
            Sfx.Play(SfxId.UiMove, 0.22f, 1.1f);
            UiCoreStyle.Select(button);
        }
    }

    [DisallowMultipleComponent]
    public sealed class CreatorCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        const float fadeTime = 0.14f;

        public event Action<CreatorCard> reached;

        public RectTransform rect { get; private set; }
        public RectTransform window { get; private set; }
        public Button button { get; private set; }
        public int option { get; set; } = -1;
        public bool hasPicture { get; private set; }
        public bool isWaiting => request != null && !request.cancelled;

        Image frame;
        Image backdrop;
        RawImage picture;
        TextMeshProUGUI caption;
        TextMeshProUGUI plus;
        RectTransform ring;
        RectTransform focus;
        RenderTexture texture;
        CharacterPortraits.Request request;
        float reveal;
        bool chosen;
        bool hovered;
        bool focused;
        bool stale = true;

        public static CreatorCard Create(Transform parent, string name, bool wide, float captionSize)
        {
            Image frame = UiKit.Panel(parent, name, UiTheme.slot);
            CreatorCard card = frame.gameObject.AddComponent<CreatorCard>();
            card.Setup(frame, wide, captionSize);
            return card;
        }

        void Setup(Image image, bool wide, float captionSize)
        {
            frame = image;
            rect = image.rectTransform;
            button = gameObject.AddComponent<Button>();
            button.targetGraphic = frame;
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.Automatic };
            button.onClick.AddListener(() => Sfx.Play(SfxId.UiConfirm, 0.4f));
            backdrop = UiKit.Panel(rect, "Window", CreatorStyle.thumb, false);
            window = backdrop.rectTransform;
            window.gameObject.AddComponent<RectMask2D>();
            Image shade = UiKit.Panel(window, "Shade", CreatorStyle.thumbShade, false);
            shade.sprite = UiCoreStyle.verticalFadeSprite;
            UiKit.Stretch(shade.rectTransform);
            picture = UiKit.CreateRect("Picture", window).gameObject.AddComponent<RawImage>();
            picture.raycastTarget = false;
            picture.color = Color.clear;
            UiKit.Stretch(picture.rectTransform);
            caption = UiKit.Label(rect, "Caption", string.Empty, captionSize, UiTheme.text, wide ? TextAlignmentOptions.Left : TextAlignmentOptions.Center);
            CreatorStyle.FitText(caption, captionSize * 0.76f, captionSize);
            ring = Ring("Chosen", UiTheme.accent, 3f);
            focus = Ring("Focus", CreatorStyle.focusRing, 2f);
        }

        RectTransform Ring(string name, Color color, float thickness)
        {
            RectTransform edge = UiKit.CreateRect(name, rect);
            UiKit.Stretch(edge);
            UiKit.Outline(edge, color, thickness);
            edge.gameObject.SetActive(false);
            return edge;
        }

        public void ShapeTile(float captionHeight)
        {
            UiKit.Stretch(window, 4f, 4f, 4f, captionHeight);
            RectTransform label = caption.rectTransform;
            label.anchorMin = Vector2.zero;
            label.anchorMax = new Vector2(1f, 0f);
            label.pivot = new Vector2(0.5f, 0f);
            label.anchoredPosition = new Vector2(0f, 1f);
            label.sizeDelta = new Vector2(-10f, captionHeight - 2f);
        }

        public void ShapeRow(float side)
        {
            window.anchorMin = Vector2.zero;
            window.anchorMax = new Vector2(0f, 1f);
            window.pivot = new Vector2(0f, 0.5f);
            window.anchoredPosition = new Vector2(5f, 0f);
            window.sizeDelta = new Vector2(side - 10f, -10f);
            UiKit.Stretch(caption.rectTransform, side + 9f, 8f, 0f, 0f);
        }

        public void Bind(int value, string text)
        {
            option = value;
            if (caption.text != text) caption.text = text;
        }

        public void SetEmpty(bool on)
        {
            if (plus == null)
            {
                if (!on) return;
                plus = UiKit.Label(window, "Plus", "+", 64f, new Color(1f, 1f, 1f, 0.3f), TextAlignmentOptions.Center);
                UiKit.Stretch(plus.rectTransform);
            }
            UiKit.SetActive(plus, on);
        }

        public void SetChosen(bool on)
        {
            chosen = on;
            stale = true;
        }

        public RenderTexture Target(float scale)
        {
            Vector2 size = window.rect.size * scale;
            int width = Mathf.Clamp(Mathf.CeilToInt(size.x), 32, 640);
            int height = Mathf.Clamp(Mathf.CeilToInt(size.y), 32, 960);
            if (texture != null && texture.width == width && texture.height == height) return texture;
            Release();
            texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { name = "CreatorCard", filterMode = FilterMode.Trilinear, useMipMap = true, autoGenerateMips = true };
            texture.Create();
            return texture;
        }

        public void Await(CharacterPortraits.Request next)
        {
            if (request != null) request.cancelled = true;
            request = next;
        }

        public void Reveal(CharacterPortraits.Request done)
        {
            if (done != null && request == done) request = null;
            hasPicture = true;
            picture.texture = texture;
        }

        public void Blank()
        {
            Await(null);
            hasPicture = false;
            reveal = 0f;
            picture.color = Color.clear;
        }

        public void Release()
        {
            Blank();
            picture.texture = null;
            Drop();
        }

        void Drop()
        {
            if (texture == null) return;
            texture.Release();
            Destroy(texture);
            texture = null;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            stale = true;
            CreatorStyle.Hover(button);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            stale = true;
        }

        public void OnSelect(BaseEventData eventData)
        {
            focused = true;
            stale = true;
            if (!(eventData is AxisEventData)) return;
            Sfx.Play(SfxId.UiMove, 0.22f, 1.1f);
            reached?.Invoke(this);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            focused = false;
            stale = true;
        }

        void Dress()
        {
            stale = false;
            bool lit = hovered || focused;
            frame.color = chosen ? CreatorStyle.cardChosen : lit ? UiTheme.slotHover : UiTheme.slot;
            backdrop.color = lit ? CreatorStyle.thumbHover : CreatorStyle.thumb;
            caption.color = chosen ? UiTheme.accent : UiTheme.text;
            UiKit.SetActive(ring, chosen);
            UiKit.SetActive(focus, lit && !chosen);
        }

        void Update()
        {
            if (stale) Dress();
            if (!hasPicture || reveal >= 1f) return;
            reveal = Mathf.MoveTowards(reveal, 1f, Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime);
            picture.color = new Color(1f, 1f, 1f, reveal);
            float size = Mathf.Lerp(0.94f, 1f, reveal * (2f - reveal));
            picture.rectTransform.localScale = new Vector3(size, size, 1f);
        }

        void OnDisable()
        {
            hovered = false;
            focused = false;
            stale = true;
        }

        void OnDestroy()
        {
            Await(null);
            Drop();
        }
    }

    [DisallowMultipleComponent]
    public sealed class CreatorSwatch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        public event Action<int> pointed;

        public RectTransform rect { get; private set; }
        public Button button { get; private set; }
        public int option { get; private set; }

        Image fill;
        TextMeshProUGUI mark;
        RectTransform ring;
        bool chosen;
        bool hovered;
        bool focused;
        bool stale = true;

        public static CreatorSwatch Create(Transform parent, Action<int> pressed)
        {
            Image frame = UiKit.Panel(parent, "Swatch", new Color(0f, 0f, 0f, 0.6f));
            CreatorSwatch swatch = frame.gameObject.AddComponent<CreatorSwatch>();
            swatch.rect = frame.rectTransform;
            swatch.button = frame.gameObject.AddComponent<Button>();
            swatch.button.targetGraphic = frame;
            swatch.button.transition = Selectable.Transition.None;
            swatch.button.navigation = new Navigation { mode = Navigation.Mode.Automatic };
            swatch.button.onClick.AddListener(() =>
            {
                Sfx.Play(SfxId.UiConfirm, 0.4f);
                pressed(swatch.option);
            });
            swatch.fill = UiKit.Panel(swatch.rect, "Fill", Color.white, false);
            swatch.mark = UiKit.Label(swatch.rect, "Mark", "=", UiTheme.headerSize, Color.white, TextAlignmentOptions.Center);
            UiKit.Stretch(swatch.mark.rectTransform);
            swatch.ring = UiKit.CreateRect("Chosen", swatch.rect);
            UiKit.Stretch(swatch.ring, -3f, -3f, -3f, -3f);
            UiKit.Outline(swatch.ring, UiTheme.accent, 3f);
            return swatch;
        }

        public void Bind(int value, Color color, bool matched)
        {
            option = value;
            color.a = 1f;
            fill.color = color;
            UiKit.SetActive(mark, matched);
            mark.color = color.grayscale > 0.5f ? new Color(0f, 0f, 0f, 0.75f) : new Color(1f, 1f, 1f, 0.85f);
        }

        public void SetChosen(bool on)
        {
            chosen = on;
            stale = true;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            stale = true;
            CreatorStyle.Hover(button);
            pointed?.Invoke(option);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            stale = true;
            pointed?.Invoke(-1);
        }

        public void OnSelect(BaseEventData eventData)
        {
            focused = true;
            stale = true;
            if (eventData is AxisEventData) Sfx.Play(SfxId.UiMove, 0.22f, 1.1f);
            pointed?.Invoke(option);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            focused = false;
            stale = true;
            pointed?.Invoke(-1);
        }

        void Update()
        {
            if (stale) Dress();
        }

        void Dress()
        {
            stale = false;
            bool lit = hovered || focused;
            float inset = chosen ? 2f : lit ? 0f : 3f;
            UiKit.Stretch(fill.rectTransform, inset, inset, inset, inset);
            UiKit.SetActive(ring, chosen);
        }

        void OnDisable()
        {
            hovered = false;
            focused = false;
            stale = true;
        }
    }

    public sealed class CreatorColorRow
    {
        const float titleHeight = 28f;
        const float swatchSize = 38f;
        const float swatchGap = 4.5f;

        public readonly RectTransform rect;

        readonly TextMeshProUGUI title;
        readonly TextMeshProUGUI value;
        readonly TextMeshProUGUI note;
        readonly List<CreatorSwatch> swatches = new List<CreatorSwatch>();
        readonly Action<Trait, int> picked;
        TraitOptions options;
        int current;

        public Trait trait { get; private set; }
        public int count { get; private set; }

        public CreatorColorRow(Transform parent, Action<Trait, int> picked)
        {
            this.picked = picked;
            rect = UiKit.CreateRect("Colors", parent);
            title = CreatorStyle.Caps(rect, "Title", string.Empty);
            value = UiCoreStyle.Line(UiKit.Label(rect, "Value", string.Empty, UiTheme.smallSize + 1f, UiTheme.text, TextAlignmentOptions.BottomRight));
            note = UiCoreStyle.Line(UiKit.Label(rect, "Note", string.Empty, UiTheme.smallSize + 1f, UiTheme.textDim, TextAlignmentOptions.Left));
        }

        public CreatorSwatch SwatchFor(int option) => option >= 0 && option < count ? swatches[option] : null;

        public float Show(Trait shown, float width, string missing)
        {
            trait = shown;
            options = CharacterTraits.Of(shown);
            title.text = options.title;
            UiCoreStyle.TopLeft(title.rectTransform, 0f, 0f, width * 0.6f, titleHeight - 4f);
            UiCoreStyle.TopLeft(value.rectTransform, width * 0.4f, 0f, width * 0.6f, titleHeight - 4f);
            bool usable = string.IsNullOrEmpty(missing);
            UiKit.SetActive(note, !usable);
            UiKit.SetActive(value, usable);
            count = usable ? options.count : 0;
            int columns = Mathf.Max(1, Mathf.FloorToInt((width + swatchGap) / (swatchSize + swatchGap)));
            while (swatches.Count < count)
            {
                CreatorSwatch swatch = CreatorSwatch.Create(rect, option => picked(trait, option));
                swatch.pointed += Point;
                swatches.Add(swatch);
            }
            for (int i = 0; i < swatches.Count; i++)
            {
                UiKit.SetActive(swatches[i], i < count);
                if (i < count) UiCoreStyle.TopLeft(swatches[i].rect, i % columns * (swatchSize + swatchGap), titleHeight + i / columns * (swatchSize + swatchGap), swatchSize, swatchSize);
            }
            int rows = (options.count + columns - 1) / columns;
            float height = titleHeight + rows * (swatchSize + swatchGap);
            if (!usable)
            {
                note.text = missing;
                UiCoreStyle.TopLeft(note.rectTransform, 0f, titleHeight, width, swatchSize);
            }
            return height;
        }

        public void Refresh(in CharacterProfile profile)
        {
            if (count == 0) return;
            current = profile[trait];
            Color matched = trait == Trait.EyeColorLeft ? profile.eyes : profile.hair;
            for (int i = 0; i < count; i++)
            {
                Color color = options.ColorAt(i, matched);
                if (trait == Trait.Lips && i == 0) color = CharacterLook.Shade(profile.skin, 0.8f);
                swatches[i].Bind(i, color, options.canMatch && i == 0);
                swatches[i].SetChosen(i == current);
            }
            Point(-1);
        }

        void Point(int option)
        {
            if (count == 0) return;
            string text = options.names[Mathf.Clamp(option >= 0 ? option : current, 0, options.count - 1)];
            if (value.text != text) value.text = text;
        }
    }

    public sealed class CreatorChoiceRow
    {
        const float titleHeight = 28f;
        const float buttonHeight = 42f;
        const float buttonGap = 6f;

        public readonly RectTransform rect;

        readonly TextMeshProUGUI title;
        readonly List<Button> buttons = new List<Button>();
        readonly Action<int> picked;

        public int count { get; private set; }

        public CreatorChoiceRow(Transform parent, string name, Action<int> picked)
        {
            this.picked = picked;
            rect = UiKit.CreateRect(name, parent);
            title = CreatorStyle.Caps(rect, "Title", string.Empty);
        }

        public Button ButtonAt(int position) => position >= 0 && position < count ? buttons[position] : null;

        public float Show(string heading, string[] names, float width)
        {
            bool titled = !string.IsNullOrEmpty(heading);
            UiKit.SetActive(title, titled);
            if (titled) title.text = heading;
            UiCoreStyle.TopLeft(title.rectTransform, 0f, 0f, width, titleHeight - 4f);
            count = names.Length;
            while (buttons.Count < count)
            {
                int position = buttons.Count;
                Button button = UiCoreStyle.Button(rect, "Choice", string.Empty, () => picked(position), UiTheme.smallSize + 2f);
                buttons.Add(button);
            }
            float top = titled ? titleHeight : 0f;
            const float letters = UiTheme.smallSize + 2f;
            const float padding = 22f;
            float spare = width - buttonGap * (count - 1);
            var needs = new float[count];
            float widest = 0f;
            float total = 0f;
            for (int i = 0; i < count; i++)
            {
                TextMeshProUGUI caption = UiCoreStyle.Caption(buttons[i]);
                caption.fontSize = letters;
                needs[i] = caption.GetPreferredValues(names[i], 1000f, 100f).x + padding;
                widest = Mathf.Max(widest, needs[i]);
                total += needs[i];
            }
            bool even = widest <= spare / count;
            float grow = even ? 0f : Mathf.Max(0f, spare - total) / count;
            float shrink = even ? 1f : Mathf.Min(1f, spare / total);
            float left = 0f;
            for (int i = 0; i < buttons.Count; i++)
            {
                UiKit.SetActive(buttons[i], i < count);
                if (i >= count) continue;
                UiCoreStyle.SetCaption(buttons[i], names[i]);
                UiCoreStyle.Caption(buttons[i]).fontSize = letters * shrink;
                float side = even ? spare / count : needs[i] * shrink + grow;
                UiCoreStyle.TopLeft((RectTransform)buttons[i].transform, left, top, side, buttonHeight);
                left += side + buttonGap;
            }
            return top + buttonHeight;
        }

        public void SetChosen(int position)
        {
            for (int i = 0; i < count; i++) CreatorStyle.Paint(buttons[i], i == position);
        }
    }

    [DisallowMultipleComponent]
    public sealed class CreatorStageInput : MonoBehaviour, IDragHandler, IScrollHandler
    {
        public event Action<Vector2> dragged;
        public event Action<float> scrolled;

        public void OnDrag(PointerEventData eventData)
        {
            dragged?.Invoke(eventData.delta);
        }

        public void OnScroll(PointerEventData eventData)
        {
            scrolled?.Invoke(Mathf.Clamp(eventData.scrollDelta.y, -1f, 1f));
        }
    }
}
