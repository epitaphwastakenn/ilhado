using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class MarkStyle
    {
        public const int alertIcon = 7;

        static readonly UiIcon[] icons = { UiIcon.Flag, UiIcon.House, UiIcon.Loot, UiIcon.Skull, UiIcon.Car, UiIcon.Pick, UiIcon.Target, UiIcon.Alert };
        static readonly string[] iconNames = { "Marco", "Base", "Saque", "Perigo", "Veículo", "Recurso", "Alvo", "Atenção" };
        static readonly string[] colorNames = { "Amarelo", "Laranja", "Vermelho", "Rosa", "Roxo", "Azul", "Verde", "Branco" };

        static readonly Color[] colors =
        {
            new Color32(255, 212, 74, 255),
            new Color32(255, 150, 60, 255),
            new Color32(255, 98, 88, 255),
            new Color32(255, 138, 196, 255),
            new Color32(186, 138, 255, 255),
            new Color32(96, 178, 255, 255),
            new Color32(112, 222, 112, 255),
            new Color32(238, 242, 246, 255)
        };

        public static readonly Color quickColor = new Color32(255, 176, 40, 255);
        public static readonly Color ink = new Color(0.06f, 0.065f, 0.08f, 1f);

        public static int iconCount => icons.Length;
        public static int colorCount => colors.Length;

        public static Sprite Icon(int index) => UiIcons.Get(icons[Mathf.Clamp(index, 0, icons.Length - 1)]);
        public static string IconName(int index) => iconNames[Mathf.Clamp(index, 0, iconNames.Length - 1)];
        public static Color ColorOf(int index) => colors[Mathf.Clamp(index, 0, colors.Length - 1)];
        public static string ColorName(int index) => colorNames[Mathf.Clamp(index, 0, colorNames.Length - 1)];
        public static Color ColorOf(MapMarks.View view) => view.isQuick ? quickColor : ColorOf(view.data.color);
    }

    public class MarkPin
    {
        const float tip = 0.07f;
        const float head = 0.64f;

        public RectTransform rect;
        public Image edge;
        public Image fill;
        public Image icon;
        float size;
        int shownIcon = -1;
        Color shownColor;
        bool badge;

        public static MarkPin Create(Transform parent, float size)
        {
            var pin = new MarkPin { rect = UiKit.CreateRect("Pino", parent), size = size };
            var middle = new Vector2(0.5f, 0.5f);
            UiKit.Place(pin.rect, middle, middle, Vector2.zero, Vector2.zero);
            pin.edge = UiKit.Panel(pin.rect, "Borda", MarkStyle.ink, false);
            pin.fill = UiKit.Panel(pin.rect, "Fundo", Color.white, false);
            pin.icon = UiKit.Panel(pin.rect, "Icone", MarkStyle.ink, false);
            pin.badge = true;
            pin.SetBadge(false);
            return pin;
        }

        public float headHeight => size * (head - tip);

        public void SetBadge(bool value)
        {
            if (badge == value) return;
            badge = value;
            var middle = new Vector2(0.5f, 0.5f);
            edge.sprite = value ? UiCoreStyle.circleSprite : UiIcons.Get(UiIcon.PinEdge);
            fill.sprite = value ? UiCoreStyle.circleSprite : UiIcons.Get(UiIcon.Pin);
            var pivot = new Vector2(0.5f, value ? 0.5f : tip);
            float round = size * 0.6f;
            UiKit.Place(edge.rectTransform, middle, pivot, Vector2.zero, Vector2.one * (value ? round + size * 0.09f : size));
            UiKit.Place(fill.rectTransform, middle, pivot, Vector2.zero, Vector2.one * (value ? round : size));
            UiKit.Place(icon.rectTransform, middle, middle, new Vector2(0f, value ? 0f : headHeight), Vector2.one * size * 0.42f);
        }

        public void Set(int iconIndex, Color color)
        {
            if (shownIcon != iconIndex)
            {
                shownIcon = iconIndex;
                icon.sprite = MarkStyle.Icon(iconIndex);
            }
            if (shownColor == color) return;
            shownColor = color;
            fill.color = color;
        }
    }
}
