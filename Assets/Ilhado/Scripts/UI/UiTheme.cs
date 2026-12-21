using UnityEngine;

namespace Ilhado
{
    public static class UiTheme
    {
        public static readonly Vector2 referenceResolution = new Vector2(1920f, 1080f);

        public static readonly Color panel = new Color(0.07f, 0.08f, 0.09f, 0.84f);
        public static readonly Color panelLight = new Color(0.13f, 0.14f, 0.16f, 0.9f);
        public static readonly Color panelHeader = new Color(0.17f, 0.18f, 0.2f, 0.95f);
        public static readonly Color border = new Color(1f, 1f, 1f, 0.12f);
        public static readonly Color overlay = new Color(0f, 0f, 0f, 0.55f);
        public static readonly Color slot = new Color(0.12f, 0.13f, 0.15f, 0.88f);
        public static readonly Color slotHover = new Color(0.24f, 0.26f, 0.29f, 0.95f);
        public static readonly Color slotBlocked = new Color(0.45f, 0.14f, 0.12f, 0.75f);
        public static readonly Color slotValid = new Color(0.16f, 0.4f, 0.18f, 0.75f);
        public static readonly Color button = new Color(0.17f, 0.18f, 0.21f, 0.95f);
        public static readonly Color buttonHover = new Color(0.27f, 0.29f, 0.33f, 1f);
        public static readonly Color buttonPressed = new Color(0.36f, 0.3f, 0.16f, 1f);
        public static readonly Color buttonDisabled = new Color(0.12f, 0.12f, 0.13f, 0.7f);
        public static readonly Color text = new Color(0.94f, 0.95f, 0.96f, 1f);
        public static readonly Color textDim = new Color(0.63f, 0.66f, 0.71f, 1f);
        public static readonly Color textDark = new Color(0.08f, 0.08f, 0.09f, 1f);
        public static readonly Color accent = new Color(0.98f, 0.72f, 0.22f, 1f);
        public static readonly Color good = new Color(0.46f, 0.86f, 0.4f, 1f);
        public static readonly Color bad = new Color(0.95f, 0.33f, 0.3f, 1f);
        public static readonly Color info = new Color(0.45f, 0.75f, 1f, 1f);
        public static readonly Color health = new Color(0.86f, 0.22f, 0.22f, 1f);
        public static readonly Color food = new Color(0.95f, 0.62f, 0.22f, 1f);
        public static readonly Color water = new Color(0.32f, 0.62f, 1f, 1f);
        public static readonly Color stamina = new Color(0.95f, 0.86f, 0.32f, 1f);
        public static readonly Color armor = new Color(0.62f, 0.7f, 0.8f, 1f);
        public static readonly Color barBackground = new Color(0f, 0f, 0f, 0.55f);

        public const float titleSize = 46f;
        public const float headerSize = 28f;
        public const float bodySize = 21f;
        public const float smallSize = 17f;
        public const float tinySize = 14f;
        public const float padding = 12f;
        public const float slotSize = 56f;
        public const float slotSpacing = 2f;
    }
}
