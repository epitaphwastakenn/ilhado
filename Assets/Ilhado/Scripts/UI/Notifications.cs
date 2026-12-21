using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class Notifications : MonoBehaviour, IHudElement
    {
        const float loweredBottom = 52f;
        const float raisedTop = ScreenTabs.height + 28f;

        public int maxEntries = 6;
        public float width = 390f;
        public float spacing = 6f;
        public float baseDuration = 4f;
        public float perCharacter = 0.04f;
        public float maxDuration = 9f;
        public float bottom = 168f;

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

        RectTransform column;
        bool headless;
        readonly List<Entry> entries = new List<Entry>();
        readonly Stack<Entry> pool = new Stack<Entry>();

        public bool raised { get; set; }
        public bool lowered { get; set; }
        public int count => entries.Count;

        public void Build(Hud owner)
        {
            headless = owner != null && owner.headless;
            column = UiKit.CreateRect("Column", transform);
            UiKit.Place(column, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-24f, bottom), new Vector2(width, 10f));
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
                existing.label.text = text + "  " + UiKit.Colored("×" + existing.count, UiTheme.textDim);
                return;
            }
            Entry entry = pool.Count > 0 ? pool.Pop() : Create();
            entry.text = text;
            entry.color = color;
            entry.count = 1;
            entry.age = 0f;
            entry.life = Duration(text);
            entry.placed = false;
            Color stripe = IsNeutral(color) ? UiTheme.accent : color;
            entry.stripe.color = stripe;
            entry.label.color = IsNeutral(color) ? UiTheme.text : Color.Lerp(color, Color.white, 0.35f);
            entry.label.text = text;
            entry.height = Mathf.Max(38f, entry.label.GetPreferredValues(text, width - 34f, 0f).y + 16f);
            entry.rect.sizeDelta = new Vector2(width, entry.height);
            entry.group.alpha = 0f;
            entry.rect.SetAsLastSibling();
            if (!entry.rect.gameObject.activeSelf) entry.rect.gameObject.SetActive(true);
            entries.Add(entry);
            while (entries.Count > Mathf.Max(1, maxEntries)) Release(0);
        }

        float Duration(string text) => Mathf.Min(maxDuration, baseDuration + text.Length * perCharacter);

        static bool IsNeutral(Color color) => color.r > 0.85f && color.g > 0.85f && color.b > 0.85f;

        Entry Create()
        {
            var entry = new Entry();
            Image background = UiKit.Panel(column, "Notice", new Color(UiTheme.panel.r, UiTheme.panel.g, UiTheme.panel.b, 0.9f), false);
            entry.rect = background.rectTransform;
            UiKit.Place(entry.rect, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(width, 38f));
            entry.group = entry.rect.gameObject.AddComponent<CanvasGroup>();
            entry.group.blocksRaycasts = false;
            entry.group.interactable = false;
            entry.stripe = UiKit.Panel(entry.rect, "Stripe", UiTheme.accent, false);
            RectTransform stripeRect = entry.stripe.rectTransform;
            stripeRect.anchorMin = new Vector2(0f, 0f);
            stripeRect.anchorMax = new Vector2(0f, 1f);
            stripeRect.pivot = new Vector2(0f, 0.5f);
            stripeRect.anchoredPosition = Vector2.zero;
            stripeRect.sizeDelta = new Vector2(4f, 0f);
            entry.label = UiKit.Label(entry.rect, "Text", string.Empty, UiTheme.smallSize + 1f, UiTheme.text, TextAlignmentOptions.Left);
            UiKit.Stretch(entry.label.rectTransform, 18f, 14f, 6f, 6f);
            return entry;
        }

        void Release(int index)
        {
            Entry entry = entries[index];
            entries.RemoveAt(index);
            entry.rect.gameObject.SetActive(false);
            pool.Push(entry);
        }

        void Update()
        {
            if (entries.Count == 0) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                Entry entry = entries[i];
                entry.age += dt;
                if (entry.age >= entry.life) Release(i);
            }
            float blend = 1f - Mathf.Exp(-14f * dt);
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
                float enter = Mathf.Clamp01(entry.age / 0.15f);
                float exit = Mathf.Clamp01((entry.life - entry.age) / 0.35f);
                float inverse = 1f - enter;
                float slide = 50f * inverse * inverse * inverse;
                entry.rect.anchoredPosition = new Vector2(slide, entry.y);
                entry.group.alpha = Mathf.Min(enter, exit);
                y += entry.height + spacing;
            }
            float height = ((RectTransform)transform).rect.height;
            column.anchoredPosition = new Vector2(column.anchoredPosition.x, raised ? height - raisedTop - y : lowered ? loweredBottom : bottom);
        }
    }
}
