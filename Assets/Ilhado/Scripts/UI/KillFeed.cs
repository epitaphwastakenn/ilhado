using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class KillFeed : MonoBehaviour, IHudElement, IHudLayer
    {
        public int maxEntries = 5;
        public float lifetime = 8f;
        public float rowHeight = 34f;
        public float spacing = 4f;
        public float maxWidth = 620f;

        static readonly Color enemyColor = new Color(1f, 0.45f, 0.4f, 1f);

        class Entry
        {
            public RectTransform rect;
            public CanvasGroup group;
            public Image accent;
            public TextMeshProUGUI label;
            public float age;
            public float y;
            public bool placed;
        }

        Hud hud;
        RectTransform column;
        readonly List<Entry> entries = new List<Entry>();
        readonly Stack<Entry> pool = new Stack<Entry>();

        public bool isEmpty => entries.Count == 0;

        public void Build(Hud owner)
        {
            hud = owner;
            column = UiKit.CreateRect("Column", transform);
            UiKit.Place(column, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -24f), new Vector2(maxWidth, 10f));
            GameEvents.killFeed += OnKill;
        }

        void OnDestroy()
        {
            GameEvents.killFeed -= OnKill;
        }

        void OnKill(KillFeedEntry kill)
        {
            if (hud == null || column == null || hud.headless) return;
            string killer = kill.killer.ToString();
            string victim = kill.victim.ToString();
            string local = Game.localPlayer != null ? Game.localPlayer.displayName : null;
            bool localKiller = !string.IsNullOrEmpty(local) && killer == local;
            bool localVictim = !string.IsNullOrEmpty(local) && victim == local;
            Entry entry = pool.Count > 0 ? pool.Pop() : Create();
            string text = Format(kill, killer, victim, localKiller, localVictim);
            entry.label.text = text;
            float textWidth = UiCoreStyle.Measure(entry.label, text, maxWidth).x;
            entry.rect.sizeDelta = new Vector2(Mathf.Min(maxWidth, textWidth + 28f), rowHeight);
            Color accent = localVictim ? UiTheme.bad : localKiller ? UiTheme.accent : new Color(1f, 1f, 1f, 0f);
            entry.accent.color = accent;
            entry.age = 0f;
            entry.placed = false;
            entry.group.alpha = 0f;
            entry.rect.SetAsLastSibling();
            if (!entry.rect.gameObject.activeSelf) entry.rect.gameObject.SetActive(true);
            entries.Add(entry);
            while (entries.Count > Mathf.Max(1, maxEntries)) Release(0);
        }

        static string Format(KillFeedEntry kill, string killer, string victim, bool localKiller, bool localVictim)
        {
            string victimText = UiKit.Colored(UiCoreStyle.Escape(victim), localVictim ? UiTheme.accent : UiTheme.text);
            bool attacked = (kill.killerKind == AttackerKind.Player || kill.killerKind == AttackerKind.Enemy) && !string.IsNullOrEmpty(killer) && killer != victim;
            if (!attacked)
            {
                string cause = string.IsNullOrEmpty(killer) ? string.Empty : "  " + UiKit.Colored(UiCoreStyle.Escape(killer), UiTheme.textDim);
                return UiKit.Colored("†", UiTheme.bad) + " " + victimText + cause;
            }
            Color killerColor = kill.killerKind == AttackerKind.Enemy ? enemyColor : localKiller ? UiTheme.accent : UiTheme.text;
            string killerText = UiKit.Colored(UiCoreStyle.Escape(killer), killerColor);
            ItemDefinition weapon = Game.items != null ? Game.items.Get(kill.weaponItem) : null;
            string weaponText = weapon != null ? "  " + UiKit.Colored("[" + weapon.displayName + "]", UiTheme.textDim) : "  " + UiKit.Colored("»", UiTheme.textDim);
            string headshot = kill.headshot ? " " + UiKit.Colored("na cabeça", UiTheme.accent) : string.Empty;
            return "<b>" + killerText + "</b>" + weaponText + headshot + "  <b>" + victimText + "</b>";
        }

        Entry Create()
        {
            var entry = new Entry();
            Image background = UiKit.Panel(column, "Kill", new Color(UiTheme.panel.r, UiTheme.panel.g, UiTheme.panel.b, 0.78f), false);
            entry.rect = background.rectTransform;
            UiKit.Place(entry.rect, new Vector2(1f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(200f, rowHeight));
            entry.group = entry.rect.gameObject.AddComponent<CanvasGroup>();
            entry.group.blocksRaycasts = false;
            entry.accent = UiKit.Panel(entry.rect, "Accent", Color.clear, false);
            RectTransform accentRect = entry.accent.rectTransform;
            accentRect.anchorMin = new Vector2(1f, 0f);
            accentRect.anchorMax = new Vector2(1f, 1f);
            accentRect.pivot = new Vector2(1f, 0.5f);
            accentRect.anchoredPosition = Vector2.zero;
            accentRect.sizeDelta = new Vector2(3f, 0f);
            entry.label = UiCoreStyle.Line(UiKit.Label(entry.rect, "Text", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Right));
            UiKit.Stretch(entry.label.rectTransform, 12f, 14f, 0f, 0f);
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
                if (entry.age >= lifetime) Release(i);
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
                float exit = Mathf.Clamp01((lifetime - entry.age) / 0.6f);
                float inverse = 1f - enter;
                entry.rect.anchoredPosition = new Vector2(40f * inverse * inverse * inverse, -entry.y);
                entry.group.alpha = Mathf.Min(enter, exit);
                y += rowHeight + spacing;
            }
        }
    }
}
