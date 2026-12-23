using UnityEngine;

namespace Ilhado
{
    public static class UiTheme
    {
        public static readonly Vector2 referenceResolution = new Vector2(1920f, 1080f);

        public static readonly Color panel = new Color(0.07f, 0.08f, 0.09f, 0.9f);
        public static readonly Color panelSolid = new Color(0.082f, 0.096f, 0.115f, 1f);
        public static readonly Color panelInset = new Color(0f, 0f, 0f, 0.2f);
        public static readonly Color panelLight = new Color(0.13f, 0.14f, 0.16f, 0.9f);
        public static readonly Color panelHeader = new Color(0.17f, 0.18f, 0.2f, 0.95f);
        public static readonly Color border = new Color(1f, 1f, 1f, 0.12f);
        public static readonly Color overlay = new Color(0f, 0f, 0f, 0.55f);
        public static readonly Color row = new Color(0.123f, 0.138f, 0.162f, 0.96f);
        public static readonly Color rowHover = new Color(0.185f, 0.205f, 0.238f, 1f);
        public static readonly Color rowSelected = new Color(0.27f, 0.23f, 0.14f, 1f);
        public static readonly Color rowSelectedHover = new Color(0.34f, 0.29f, 0.17f, 1f);
        public static readonly Color slot = new Color(0.12f, 0.13f, 0.15f, 0.88f);
        public static readonly Color slotHover = new Color(0.24f, 0.26f, 0.29f, 0.95f);
        public static readonly Color slotBlocked = new Color(0.45f, 0.14f, 0.12f, 0.75f);
        public static readonly Color slotValid = new Color(0.16f, 0.4f, 0.18f, 0.75f);
        public static readonly Color button = new Color(0.17f, 0.18f, 0.21f, 0.95f);
        public static readonly Color buttonHover = new Color(0.27f, 0.29f, 0.33f, 1f);
        public static readonly Color buttonPressed = new Color(0.36f, 0.3f, 0.16f, 1f);
        public static readonly Color buttonDisabled = new Color(0.12f, 0.12f, 0.13f, 0.7f);
        public static readonly Color accentFill = new Color(0.62f, 0.44f, 0.1f, 0.96f);
        public static readonly Color accentFillHover = new Color(0.78f, 0.56f, 0.14f, 1f);
        public static readonly Color accentFillPressed = new Color(0.5f, 0.35f, 0.08f, 1f);
        public static readonly Color switchOn = new Color(0.28f, 0.6f, 0.24f, 1f);
        public static readonly Color switchOff = new Color(0.24f, 0.26f, 0.29f, 1f);
        public static readonly Color text = new Color(0.94f, 0.95f, 0.96f, 1f);
        public static readonly Color textSoft = new Color(0.78f, 0.8f, 0.84f, 1f);
        public static readonly Color textDim = new Color(0.63f, 0.66f, 0.71f, 1f);
        public static readonly Color textDark = new Color(0.08f, 0.08f, 0.09f, 1f);
        public static readonly Color accent = new Color(0.98f, 0.72f, 0.22f, 1f);
        public static readonly Color good = new Color(0.46f, 0.86f, 0.4f, 1f);
        public static readonly Color bad = new Color(0.95f, 0.33f, 0.3f, 1f);
        public static readonly Color info = new Color(0.45f, 0.75f, 1f, 1f);
        public static readonly Color health = new Color(0.86f, 0.22f, 0.22f, 1f);
        public static readonly Color temporaryHealth = new Color(0.36f, 0.78f, 0.95f, 1f);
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
        public const float sectionSize = 15f;
        public const float padding = 12f;
        public const float gapTiny = 4f;
        public const float gapSmall = 8f;
        public const float gap = 12f;
        public const float gapLarge = 18f;
        public const float gapHuge = 24f;
        public const float buttonSmall = 34f;
        public const float buttonHeight = 44f;
        public const float buttonLarge = 52f;
        public const float slotSize = 60f;
        public const float slotSpacing = 2f;
    }
}
