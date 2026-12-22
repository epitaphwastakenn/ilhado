using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class UiCoreStyle
    {
        public const string shadowMaterialPath = "Fonts & Materials/LiberationSans SDF - Drop Shadow";
        public const string outlineMaterialPath = "Fonts & Materials/LiberationSans SDF - Outline";
        public const float headerHeight = 52f;
        public const float rowHeight = 44f;

        static Material shadowMaterial;
        static Material outlineMaterial;
        static bool materialsLoaded;
        static Sprite circle;
        static Sprite horizontalFade;
        static Sprite verticalFade;
        static Sprite radial;
        static Sprite arc;
        static Sprite shadow;
        static TextMeshProUGUI ruler;

        static TextMeshProUGUI Ruler()
        {
            if (ruler != null) return ruler;
            var holder = new GameObject("UiRuler", typeof(RectTransform));
            Object.DontDestroyOnLoad(holder);
            ruler = holder.AddComponent<TextMeshProUGUI>();
            ruler.raycastTarget = false;
            return ruler;
        }

        public static Vector2 MeasureBold(string text, float size)
        {
            Ruler();
            if (UiKit.font != null) ruler.font = UiKit.font;
            ruler.fontSize = size;
            ruler.fontStyle = FontStyles.Bold;
            ruler.fontWeight = FontWeight.Regular;
            ruler.characterSpacing = 0f;
            ruler.richText = true;
            ruler.textWrappingMode = TextWrappingModes.NoWrap;
            return ruler.GetPreferredValues(text, float.MaxValue, float.MaxValue);
        }

        public static Vector2 Measure(TMP_Text label, string text, float room = 0f)
        {
            Ruler().font = label.font;
            ruler.fontSize = label.fontSize;
            ruler.fontStyle = label.fontStyle;
            ruler.fontWeight = label.fontWeight;
            ruler.characterSpacing = label.characterSpacing;
            ruler.lineSpacing = label.lineSpacing;
            ruler.paragraphSpacing = label.paragraphSpacing;
            ruler.richText = label.richText;
            ruler.textWrappingMode = room > 0f ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            if (room <= 0f) return ruler.GetPreferredValues(text, float.MaxValue, float.MaxValue);
            ruler.rectTransform.sizeDelta = new Vector2(room, 100f);
            ruler.margin = new Vector4(0f, 0f, 0f, ruler.margin.w > 0f ? 0f : 1f);
            return ruler.GetPreferredValues(text, room, float.MaxValue);
        }

        public static Material shadowText
        {
            get
            {
                LoadMaterials();
                return shadowMaterial;
            }
        }

        public static Material outlineText
        {
            get
            {
                LoadMaterials();
                return outlineMaterial;
            }
        }

        public static Sprite circleSprite
        {
            get
            {
                if (circle == null) circle = CreateSprite(CircleTexture(64), "UiCircle");
                return circle;
            }
        }

        public static Sprite horizontalFadeSprite
        {
            get
            {
                if (horizontalFade == null) horizontalFade = CreateSprite(FadeTexture(256, 4, true), "UiFadeHorizontal");
                return horizontalFade;
            }
        }

        public static Sprite verticalFadeSprite
        {
            get
            {
                if (verticalFade == null) verticalFade = CreateSprite(FadeTexture(4, 256, false), "UiFadeVertical");
                return verticalFade;
            }
        }

        public static Sprite radialSprite
        {
            get
            {
                if (radial == null) radial = CreateSprite(RadialTexture(128), "UiRadial");
                return radial;
            }
        }

        public static Sprite arcSprite
        {
            get
            {
                if (arc == null) arc = CreateSprite(ArcTexture(160, 48), "UiArc");
                return arc;
            }
        }

        public static Sprite shadowSprite
        {
            get
            {
                if (shadow == null) shadow = CreateShadow();
                return shadow;
            }
        }

        public static TextMeshProUGUI Text(Transform parent, string name, string text, float size, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Left)
        {
            TextMeshProUGUI label = UiKit.Label(parent, name, text, size, color, alignment);
            Material material = shadowText;
            if (material != null) label.fontSharedMaterial = material;
            return label;
        }

        public static TextMeshProUGUI OutlinedText(Transform parent, string name, string text, float size, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Left)
        {
            TextMeshProUGUI label = UiKit.Label(parent, name, text, size, color, alignment);
            Material material = outlineText;
            if (material != null) label.fontSharedMaterial = material;
            return label;
        }

        public static TextMeshProUGUI Line(TextMeshProUGUI label)
        {
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Ellipsis;
            return label;
        }

        public static Image Overlay(Transform parent, Color color)
        {
            Image overlay = UiKit.Panel(parent, "Overlay", color);
            UiKit.Stretch(overlay.rectTransform);
            return overlay;
        }

        public static RectTransform TopLeft(RectTransform rect, float x, float y, float width, float height)
        {
            return UiKit.Place(rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -y), new Vector2(width, height));
        }

        public static Button Button(Transform parent, string name, string label, UnityAction onClick, float fontSize = UiTheme.bodySize)
        {
            Button button = UiKit.Button(parent, name, label, onClick, fontSize);
            button.gameObject.AddComponent<MenuButtonFx>().Setup(button, Caption(button), 0f);
            return button;
        }

        public static Button MenuButton(Transform parent, string name, string label, UnityAction onClick, float fontSize)
        {
            Button button = UiKit.Button(parent, name, label, onClick, fontSize);
            TextMeshProUGUI caption = Caption(button);
            caption.alignment = TextAlignmentOptions.Left;
            UiKit.Stretch(caption.rectTransform, 22f, 12f, 2f, 2f);
            button.gameObject.AddComponent<MenuButtonFx>().Setup(button, caption, 10f);
            return button;
        }

        public static Button AccentButton(Transform parent, string name, string label, UnityAction onClick, float fontSize = UiTheme.bodySize)
        {
            Button button = Button(parent, name, label, onClick, fontSize);
            ColorBlock colors = button.colors;
            colors.normalColor = UiTheme.accentFill;
            colors.highlightedColor = UiTheme.accentFillHover;
            colors.selectedColor = UiTheme.accentFillHover;
            colors.pressedColor = UiTheme.accentFillPressed;
            button.colors = colors;
            Caption(button).fontStyle = FontStyles.Bold;
            return button;
        }

        public static TextMeshProUGUI Caption(Button button)
        {
            return button != null ? button.GetComponentInChildren<TextMeshProUGUI>(true) : null;
        }

        public static void SetCaption(Button button, string text)
        {
            TextMeshProUGUI caption = Caption(button);
            if (caption != null && caption.text != text) caption.text = text;
        }

        public static void Select(Selectable selectable)
        {
            EventSystem system = EventSystem.current;
            if (system == null || selectable == null || !selectable.isActiveAndEnabled || !selectable.IsInteractable()) return;
            if (system.alreadySelecting) return;
            system.SetSelectedGameObject(selectable.gameObject);
        }

        public static void Unhover(GameObject target)
        {
            EventSystem system = EventSystem.current;
            if (system == null || GameInput.usingPad || system.alreadySelecting || system.currentSelectedGameObject != target) return;
            system.SetSelectedGameObject(null);
        }

        public static void ClearSelection()
        {
            EventSystem system = EventSystem.current;
            if (system == null || system.alreadySelecting) return;
            system.SetSelectedGameObject(null);
        }

        public static bool IsEditingText()
        {
            EventSystem system = EventSystem.current;
            if (system == null) return false;
            GameObject selected = system.currentSelectedGameObject;
            if (selected == null || !selected.TryGetComponent(out TMP_InputField field)) return false;
            return field.isFocused;
        }

        public static string Hex(Color color) => "#" + ColorUtility.ToHtmlStringRGB(color);

        public static string Escape(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            if (text.IndexOf('<') < 0) return text;
            return "<noparse>" + text.Replace("</noparse>", string.Empty).Replace("</NOPARSE>", string.Empty) + "</noparse>";
        }

        static void LoadMaterials()
        {
            if (materialsLoaded) return;
            materialsLoaded = true;
            shadowMaterial = Compatible(Resources.Load<Material>(shadowMaterialPath));
            outlineMaterial = Compatible(Resources.Load<Material>(outlineMaterialPath));
        }

        static Material Compatible(Material material)
        {
            TMP_FontAsset font = UiKit.font != null ? UiKit.font : TMP_Settings.defaultFontAsset;
            if (material == null || font == null) return null;
            return material.mainTexture == font.atlasTexture ? material : null;
        }

        static Sprite CreateSprite(Texture2D texture, string name)
        {
            texture.name = name;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            texture.Apply(false, false);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
            sprite.name = name;
            return sprite;
        }

        static Texture2D CircleTexture(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            float radius = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - radius;
                    float dy = y + 0.5f - radius;
                    float alpha = Mathf.Clamp01(radius - 0.5f - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                }
            }
            texture.SetPixels32(pixels);
            return texture;
        }

        static Texture2D FadeTexture(int width, int height, bool horizontal)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float t = horizontal ? (x + 0.5f) / width : (y + 0.5f) / height;
                    float alpha = Mathf.Pow(1f - t, 1.6f);
                    pixels[y * width + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                }
            }
            texture.SetPixels32(pixels);
            return texture;
        }

        static Texture2D RadialTexture(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 1.15f, distance));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                }
            }
            texture.SetPixels32(pixels);
            return texture;
        }

        static Sprite CreateShadow()
        {
            const int size = 64;
            const float reach = 24f;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "UiShadow", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(reach - x - 0.5f, x + 0.5f - size + reach));
                    float dy = Mathf.Max(0f, Mathf.Max(reach - y - 0.5f, y + 0.5f - size + reach));
                    float fade = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy) / reach);
                    pixels[y * size + x] = new Color32(0, 0, 0, (byte)Mathf.RoundToInt(fade * fade * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(28f, 28f, 28f, 28f));
        }

        static Texture2D ArcTexture(int width, int height)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color32[width * height];
            float centerX = width * 0.5f;
            float centerY = -200f;
            float radius = 200f + height * 0.5f;
            float thickness = height * 0.32f;
            float maxAngle = Mathf.Atan2(width * 0.5f, radius);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = x + 0.5f - centerX;
                    float dy = y + 0.5f - centerY;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float band = Mathf.Clamp01(1f - Mathf.Abs(distance - radius) / thickness);
                    float angle = Mathf.Abs(Mathf.Atan2(dx, dy)) / maxAngle;
                    float spread = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1f, angle));
                    float alpha = band * band * spread;
                    pixels[y * width + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                }
            }
            texture.SetPixels32(pixels);
            return texture;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            shadowMaterial = null;
            outlineMaterial = null;
            materialsLoaded = false;
            circle = null;
            horizontalFade = null;
            verticalFade = null;
            radial = null;
            arc = null;
            shadow = null;
        }
    }
}
