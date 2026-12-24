using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class Notifications : MonoBehaviour, IHudElement
    {
        const float textSide = 18f;
        const float lineHeight = 40f;
        const float longestLine = 760f;

        public int maxEntries = 6;
        public float width = 340f;
        public float spacing = 6f;
        public float baseDuration = 4f;
        public float perCharacter = 0.04f;
        public float maxDuration = 9f;

        class Entry
        {
            public RectTransform rect;
            public CanvasGroup group;
            public Image stripe;
            public TextMeshProUGUI label;
            public string text;
            public Color color;
            public int count;
            public float age;
            public float life;
            public float height;
            public float y;
            public bool placed;
        }

        Hud hud;
        HudSlot slot;
        RectTransform column;
        Entry line;
        Entry lineSource;
        int lineCount;
        bool headless;
        Canvas canvas;
        readonly List<Entry> entries = new List<Entry>();
        readonly Stack<Entry> pool = new Stack<Entry>();

        public bool raised => compact;
        public bool lowered => compact;
        public int count => entries.Count;
        public string shownLine => compact && line.group.alpha > 0f ? line.label.text : string.Empty;

        bool compact => hud != null && hud.root != null && (!hud.root.inGame || hud.root.anyScreenOpen);

        public void Build(Hud owner)
        {
            hud = owner;
            canvas = GetComponent<Canvas>();
            headless = owner != null && owner.headless;
            column = UiKit.CreateRect("Column", transform);
            UiKit.Place(column, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-HudStack.edge, HudStack.edge), new Vector2(width, 10f));
            slot = owner.stack.Add(HudZone.Weapon, column, 100);
            line = Create(transform);
            line.label.textWrappingMode = TextWrappingModes.NoWrap;
            line.label.overflowMode = TextOverflowModes.Ellipsis;
            line.group.alpha = 0f;
            GameEvents.notified += Show;
        }

        void OnDestroy()
        {
            GameEvents.notified -= Show;
        }

        public void Show(string text, Color color)
        {
            if (string.IsNullOrEmpty(text) || column == null || headless) return;
            for (int i = 0; i < entries.Count; i++)
            {
                Entry existing = entries[i];
                if (existing.text != text || existing.age > existing.life - 0.35f) continue;
                existing.count++;
                existing.age = Mathf.Min(existing.age, 0.15f);
                existing.life = Duration(text);
                existing.label.text = Counted(existing);
                existing.height = HeightOf(existing.label, existing.label.text);
                existing.rect.sizeDelta = new Vector2(width, existing.height);
                return;
            }
            Entry entry = pool.Count > 0 ? pool.Pop() : Create(column);
            entry.text = text;
            entry.color = color;
            entry.count = 1;
            entry.age = 0f;
            entry.life = Duration(text);
            entry.placed = false;
            Paint(entry, color);
            entry.label.text = text;
            entry.height = HeightOf(entry.label, text);
            entry.rect.sizeDelta = new Vector2(width, entry.height);
            entry.group.alpha = 0f;
            entry.rect.SetAsLastSibling();
            if (!entry.rect.gameObject.activeSelf) entry.rect.gameObject.SetActive(true);
            entries.Add(entry);
            while (entries.Count > Mathf.Max(1, maxEntries)) Release(0);
        }

        float HeightOf(TextMeshProUGUI label, string text) => Mathf.Max(38f, UiCoreStyle.Measure(label, text, width - textSide * 2f).y + 18f);

        static string Counted(Entry entry) => entry.count > 1 ? entry.text + "  " + UiKit.Colored("×" + entry.count, UiTheme.textDim) : entry.text;

        static void Paint(Entry entry, Color color)
        {
            entry.stripe.color = IsNeutral(color) ? UiTheme.accent : color;
            entry.label.color = IsNeutral(color) ? UiTheme.text : Color.Lerp(color, UiTheme.text, 0.7f);
        }

        float Duration(string text) => Mathf.Min(maxDuration, baseDuration + text.Length * perCharacter);

        static bool IsNeutral(Color color) => color.r > 0.85f && color.g > 0.85f && color.b > 0.85f;

        static Entry Create(Transform parent)
        {
            var entry = new Entry();
            Image background = UiKit.Panel(parent, "Notice", InventoryUi.WithAlpha(UiTheme.panelSolid, 0.94f), false);
            entry.rect = background.rectTransform;
            UiKit.Place(entry.rect, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(100f, 38f));
            InventoryUi.Frame(entry.rect, UiTheme.border, 1f);
            entry.group = entry.rect.gameObject.AddComponent<CanvasGroup>();
            entry.group.blocksRaycasts = false;
            entry.group.interactable = false;
            entry.stripe = UiKit.Panel(entry.rect, "Stripe", UiTheme.accent, false);
            UiCoreStyle.LeftStripe(entry.stripe.rectTransform, 4f);
            entry.label = UiKit.Label(entry.rect, "Text", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left);
            UiKit.Stretch(entry.label.rectTransform, textSide, textSide - 4f, 4f, 4f);
            return entry;
        }

        void Release(int index)
        {
            Entry entry = entries[index];
            entries.RemoveAt(index);
            entry.rect.gameObject.SetActive(false);
            pool.Push(entry);
            if (lineSource == entry) lineSource = null;
        }

        void Update()
        {
            bool small = compact;
            if (column.gameObject.activeSelf == small) column.gameObject.SetActive(!small);
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                Entry entry = entries[i];
                entry.age += dt;
                if (entry.age >= entry.life) Release(i);
            }
            slot.Show(!small && entries.Count > 0, 0f);
            UpdateLine(small && entries.Count > 0 && !InviteShown() ? entries[entries.Count - 1] : null);
            if (!small && entries.Count > 0) Arrange(1f - Mathf.Exp(-14f * dt));
            bool full = entries.Count > 0 || line.group.alpha > 0f;
            if (canvas != null && canvas.enabled != full) canvas.enabled = full;
        }

        bool InviteShown() => hud.groupHints != null && hud.groupHints.shownInvite.Length > 0;

        void UpdateLine(Entry source)
        {
            if (source == null)
            {
                if (line.group.alpha > 0f) line.group.alpha = 0f;
                lineSource = null;
                return;
            }
            if (source != lineSource || source.count != lineCount)
            {
                lineSource = source;
                lineCount = source.count;
                Paint(line, source.color);
                line.label.text = Counted(source).Replace("\n", "  ·  ");
                line.rect.sizeDelta = new Vector2(Mathf.Min(longestLine, UiCoreStyle.Measure(line.label, line.label.text).x + textSide * 2f), lineHeight);
            }
            var top = new Vector2(0.5f, 1f);
            UiKit.Place(line.rect, top, top, new Vector2(hud.noticeCenter, -hud.noticeTop), line.rect.sizeDelta);
            line.group.alpha = Presence(source);
        }

        static float Presence(Entry entry) => Mathf.Min(Mathf.Clamp01(entry.age / 0.15f), Mathf.Clamp01((entry.life - entry.age) / 0.35f));

        void Arrange(float blend)
        {
            float y = 0f;
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                Entry entry = entries[i];
                if (!entry.placed)
                {
                    entry.placed = true;
                    entry.y = y;
                }
                entry.y = Mathf.Lerp(entry.y, y, blend);
                float inverse = 1f - Mathf.Clamp01(entry.age / 0.15f);
                entry.rect.anchoredPosition = new Vector2(50f * inverse * inverse * inverse, entry.y);
                entry.group.alpha = Presence(entry);
                y += entry.height + spacing;
            }
        }
    }
}
