using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudWeather : MonoBehaviour, IHudElement, IHudLayer
    {
        struct Mover
        {
            public RectTransform rect;
            public Vector2 rest;
            public Vector2 travel;
            public float speed;
            public float phase;
            public bool swing;
        }

        const float margin = 24f;
        const float height = 40f;
        const float explainDelay = 9f;
        const float narrow = 236f;
        const float wide = 300f;

        static readonly Color cloudColor = new Color(0.8f, 0.85f, 0.9f, 1f);
        static readonly Color stormColor = new Color(0.55f, 0.6f, 0.68f, 1f);
        static readonly Color rainColor = new Color(0.45f, 0.75f, 1f, 1f);
        static readonly Color snowColor = new Color(0.93f, 0.97f, 1f, 1f);
        static readonly Color sandColor = new Color(0.93f, 0.74f, 0.45f, 1f);
        static readonly Color sunColor = new Color(1f, 0.72f, 0.28f, 1f);
        static readonly Color boltColor = new Color(1f, 0.88f, 0.4f, 1f);
        static readonly Color lavaColor = new Color(1f, 0.42f, 0.14f, 1f);

        readonly GameObject[] icons = new GameObject[10];
        readonly List<Mover> movers = new List<Mover>();
        Hud hud;
        RectTransform root;
        CanvasGroup group;
        TextMeshProUGUI title;
        TextMeshProUGUI detail;
        Image stripe;
        WeatherKind shown = WeatherKind.Clear;
        double explained = -1.0;
        int state = -1;
        float alpha;
        float noteAt;
        float width = narrow;

        public bool isShown => alpha > 0.01f;
        public RectTransform panel => root;

        public bool isEmpty => !root.gameObject.activeSelf;

        public void Build(Hud owner)
        {
            hud = owner;
            Image background = UiKit.Panel(transform, "Clima", UiTheme.panel, false);
            root = background.rectTransform;
            UiKit.Place(root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(margin, -margin), new Vector2(narrow, height));
            group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            UiKit.Outline(root, UiTheme.border, 1f);
            stripe = UiKit.Panel(root, "Faixa", UiTheme.info, false);
            RectTransform edge = stripe.rectTransform;
            edge.anchorMin = Vector2.zero;
            edge.anchorMax = new Vector2(0f, 1f);
            edge.pivot = new Vector2(0f, 0.5f);
            edge.offsetMin = Vector2.zero;
            edge.offsetMax = new Vector2(3f, 0f);
            RectTransform seat = UiKit.CreateRect("Icone", root);
            UiKit.Place(seat, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(28f, -height * 0.5f), new Vector2(40f, 40f));
            for (int i = 1; i < icons.Length; i++) icons[i] = Draw((WeatherKind)i, seat);
            title = UiCoreStyle.Line(UiKit.Label(root, "Nome", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Left));
            title.fontStyle = FontStyles.Bold;
            UiKit.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(54f, -6f), new Vector2(176f, 28f));
            detail = UiKit.Label(root, "Efeito", string.Empty, UiTheme.smallSize - 1f, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            detail.textWrappingMode = TextWrappingModes.Normal;
            UiKit.Place(detail.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -height + 1f), new Vector2(216f, 40f));
            root.gameObject.SetActive(false);
        }

        GameObject Draw(WeatherKind kind, RectTransform seat)
        {
            RectTransform icon = UiKit.CreateRect(kind.ToString(), seat);
            UiKit.Stretch(icon);
            switch (kind)
            {
                case WeatherKind.Rain:
                    Cloud(icon, cloudColor);
                    for (int i = 0; i < 3; i++) Move(Bar(icon, new Vector2(-8f + i * 8f, -11f), new Vector2(2.5f, 8f), -14f, rainColor), new Vector2(-2f, -5f), 2.4f, i * 0.37f, false);
                    break;
                case WeatherKind.Storm:
                    Cloud(icon, stormColor);
                    Bar(icon, new Vector2(1.5f, -7f), new Vector2(3.4f, 10f), -28f, boltColor);
                    Bar(icon, new Vector2(1f, -11f), new Vector2(8f, 3f), 0f, boltColor);
                    Bar(icon, new Vector2(0.4f, -15f), new Vector2(3.4f, 10f), -28f, boltColor);
                    Move(Bar(icon, new Vector2(-10f, -11f), new Vector2(2.5f, 7f), -14f, rainColor), new Vector2(-2f, -5f), 2.8f, 0f, false);
                    Move(Bar(icon, new Vector2(11f, -11f), new Vector2(2.5f, 7f), -14f, rainColor), new Vector2(-2f, -5f), 2.8f, 0.5f, false);
                    break;
                case WeatherKind.Snow:
                    Cloud(icon, cloudColor);
                    for (int i = 0; i < 3; i++) Move(Dot(icon, new Vector2(-8f + i * 8f, -11f), 5f, snowColor), new Vector2(0f, -6f), 0.7f, i * 0.33f, false);
                    break;
                case WeatherKind.Blizzard:
                    for (int i = 0; i < 3; i++) Move(Bar(icon, new Vector2(-3f + i % 2 * 6f, 9f - i * 9f), new Vector2(20f, 2.6f), 0f, cloudColor), new Vector2(5f, 0f), 1.1f, i * 0.31f, true);
                    for (int i = 0; i < 4; i++) Move(Dot(icon, new Vector2(-15f + i * 7f, 4f - i % 2 * 9f), 5f, snowColor), new Vector2(8f, -4f), 1.5f, i * 0.27f, false);
                    break;
                case WeatherKind.Sandstorm:
                    for (int i = 0; i < 4; i++) Move(Bar(icon, new Vector2(-2f + i % 2 * 5f, 12f - i * 8f), new Vector2(26f - i % 2 * 8f, 3.4f), 0f, sandColor), new Vector2(5f, 0f), 1.4f, i * 0.23f, true);
                    break;
                case WeatherKind.Tornado:
                    for (int i = 0; i < 5; i++) Move(Bar(icon, new Vector2(3f - i * 1.1f, 13f - i * 6.4f), new Vector2(29f - i * 5.6f, 3.6f), -4f, Color.Lerp(cloudColor, stormColor, i * 0.2f)), new Vector2(6f - i * 0.6f, 0f), 1.5f, i * 0.17f, true);
                    Move(Dot(icon, new Vector2(-12f, -13f), 4f, sandColor), new Vector2(20f, 3f), 1.3f, 0f, false);
                    Move(Dot(icon, new Vector2(9f, -9f), 3.4f, sandColor), new Vector2(-17f, 4f), 1.3f, 0.45f, false);
                    break;
                case WeatherKind.Eruption:
                    for (int i = 0; i < 4; i++) Bar(icon, new Vector2(0f, -15f + i * 5.4f), new Vector2(33f - i * 7f, 5.8f), 0f, Color.Lerp(stormColor, cloudColor, i * 0.12f));
                    Bar(icon, new Vector2(1.5f, 1.4f), new Vector2(9f, 3f), 0f, lavaColor);
                    Bar(icon, new Vector2(4f, -6f), new Vector2(3f, 12f), 16f, lavaColor);
                    for (int i = 0; i < 3; i++) Move(Dot(icon, new Vector2(-3f + i * 3f, 4f), 4.4f, i == 1 ? boltColor : lavaColor), new Vector2(-8f + i * 8f, 13f), 1.5f, i * 0.33f, false);
                    break;
                case WeatherKind.Heat:
                    Dot(icon, Vector2.zero, 17f, sunColor);
                    for (int i = 0; i < 8; i++) Bar(icon, Quaternion.Euler(0f, 0f, i * 45f) * Vector3.up * 14f, new Vector2(2.6f, 6f), i * 45f, sunColor);
                    break;
                default:
                    for (int i = 0; i < 4; i++) Move(Bar(icon, new Vector2(i % 2 * 6f - 3f, 11f - i * 7f), new Vector2(24f, 3f), 0f, new Color(0.84f, 0.88f, 0.92f, 1f - i * 0.13f)), new Vector2(4f, 0f), 0.35f, i * 0.25f, true);
                    break;
            }
            icon.gameObject.SetActive(false);
            return icon.gameObject;
        }

        static void Cloud(RectTransform icon, Color color)
        {
            Dot(icon, new Vector2(-8f, 3f), 14f, color);
            Dot(icon, new Vector2(1f, 7f), 19f, color);
            Dot(icon, new Vector2(10f, 3f), 13f, color);
            Bar(icon, new Vector2(1f, 0f), new Vector2(24f, 9f), 0f, color);
        }

        static RectTransform Dot(RectTransform parent, Vector2 position, float size, Color color)
        {
            Image dot = UiKit.Panel(parent, "Ponto", color, false);
            dot.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, new Vector2(size, size));
            return dot.rectTransform;
        }

        static RectTransform Bar(RectTransform parent, Vector2 position, Vector2 size, float turn, Color color)
        {
            Image bar = UiKit.Panel(parent, "Risco", color, false);
            UiKit.Place(bar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, size);
            bar.rectTransform.localRotation = Quaternion.Euler(0f, 0f, turn);
            return bar.rectTransform;
        }

        void Move(RectTransform rect, Vector2 travel, float speed, float phase, bool swing) => movers.Add(new Mover { rect = rect, rest = rect.anchoredPosition, travel = travel, speed = speed, phase = phase, swing = swing });

        void Update()
        {
            bool visible = hud != null && hud.isVisible && Weather.kind != WeatherKind.Clear && WeatherSystem.instance != null;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            alpha = Mathf.MoveTowards(alpha, visible ? 1f : 0f, dt * 2.5f);
            if (alpha <= 0f)
            {
                if (root.gameObject.activeSelf) root.gameObject.SetActive(false);
                return;
            }
            if (!root.gameObject.activeSelf) root.gameObject.SetActive(true);
            if (group.alpha != alpha) group.alpha = alpha;
            if (!visible) return;
            if (Weather.kind != shown) Dress(Weather.kind);
            Explain();
            Mood();
            bool map = hud.minimap != null && hud.minimap.isShown;
            float top = map ? -(hud.minimap.margin + hud.minimap.diameter + 14f) : -margin;
            if (!Mathf.Approximately(root.anchoredPosition.y, top)) root.anchoredPosition = new Vector2(margin, top);
            float time = Time.unscaledTime;
            for (int i = 0; i < movers.Count; i++)
            {
                Mover mover = movers[i];
                if (!mover.rect.gameObject.activeInHierarchy) continue;
                float share = mover.swing ? Mathf.Sin((time * mover.speed + mover.phase) * Mathf.PI * 2f) * 0.5f : Mathf.Repeat(time * mover.speed + mover.phase, 1f);
                mover.rect.anchoredPosition = mover.rest + mover.travel * share;
            }
        }

        void Dress(WeatherKind kind)
        {
            for (int i = 1; i < icons.Length; i++) icons[i].SetActive(i == (int)kind);
            shown = kind;
            state = -1;
            noteAt = 0f;
            title.text = WeatherPlan.Of(kind).title;
            width = kind == WeatherKind.Tornado || kind == WeatherKind.Eruption ? wide : Mathf.Clamp(title.GetPreferredValues(title.text).x + 68f, narrow, wide);
            title.rectTransform.sizeDelta = new Vector2(width - 60f, title.rectTransform.sizeDelta.y);
            detail.rectTransform.sizeDelta = new Vector2(width - 20f, detail.rectTransform.sizeDelta.y);
        }

        string TornadoNote(out Color color, out bool danger)
        {
            danger = false;
            color = UiTheme.textDim;
            if (!Tornado.isLive || Game.localPlayer == null) return string.Empty;
            Vector3 feet = Game.localPlayer.transform.position;
            float gap = Tornado.Distance(feet);
            int metres = Mathf.Max(0, Mathf.RoundToInt(gap / 10f) * 10);
            if (Tornado.grow < 0.6f)
            {
                color = UiTheme.accent;
                return "Se formando a " + metres + " m";
            }
            if (Tornado.rope > 0.35f) return "Perdendo força a " + metres + " m";
            bool safe = Weather.exposure01 < 0.5f && (Game.localPlayer.seat == null || !Game.localPlayer.seat.isLinked);
            if (gap < Tornado.reach * 1.5f && safe)
            {
                color = UiTheme.good;
                bool weak = Game.localPlayer.motor != null && Game.localPlayer.motor.windExposure > 0.1f && gap < Tornado.reach;
                if (weak) color = UiTheme.accent;
                return weak ? "Parede de madeira: segura só um pouco" : "Abrigado, tornado a " + metres + " m";
            }
            danger = gap < 180f;
            color = danger ? UiTheme.bad : UiTheme.accent;
            if (gap < Tornado.core * 1.4f) return "Em cima de você!";
            Vector3 way = feet - Tornado.foot;
            way.y = 0f;
            float closing = Vector3.Dot(Tornado.velocity, way.normalized);
            return "A " + metres + " m, " + (closing > 2f ? "vindo para cá!" : closing < -2f ? "se afastando" : "passando ao lado");
        }

        static string VolcanoNote(out Color color, out bool danger)
        {
            danger = false;
            color = UiTheme.textDim;
            if (!Volcano.isLive || Game.localPlayer == null) return string.Empty;
            Vector3 feet = Game.localPlayer.transform.position;
            int metres = Mathf.Max(0, Mathf.RoundToInt(Volcano.Distance(feet) / 10f) * 10);
            if (Volcano.age < VolcanoPlan.blastAt)
            {
                danger = metres < VolcanoPlan.reachMost;
                color = danger ? UiTheme.bad : UiTheme.accent;
                return danger ? "Vai explodir! Desça a encosta" : "Tremendo a " + metres + " m";
            }
            if (Volcano.burns && Volcano.LavaGap(feet) < 14f)
            {
                danger = true;
                color = UiTheme.bad;
                return "Lava aqui do lado!";
            }
            if (!Volcano.isAngry) return "Esfriando a " + metres + " m";
            if (metres < VolcanoPlan.reachMost + 10f)
            {
                bool roofed = Weather.exposure01 < 0.5f;
                danger = !roofed;
                color = roofed ? UiTheme.good : UiTheme.bad;
                return roofed ? "Abrigado das pedras" : "Pedras caindo aqui! Procure um teto";
            }
            color = UiTheme.accent;
            return "Longe das pedras, a " + metres + " m";
        }

        void Mood()
        {
            if (shown == WeatherKind.Tornado || shown == WeatherKind.Eruption)
            {
                if (Time.unscaledTime < noteAt) return;
                noteAt = Time.unscaledTime + 0.4f;
                bool danger;
                Color tint;
                string note = shown == WeatherKind.Eruption ? VolcanoNote(out tint, out danger) : TornadoNote(out tint, out danger);
                state = -1;
                if (detail.text == note && detail.color == tint) return;
                detail.text = note;
                detail.color = tint;
                stripe.color = danger ? UiTheme.bad : UiTheme.accent;
                root.sizeDelta = new Vector2(width, height + (string.IsNullOrEmpty(note) ? 0f : Mathf.Min(40f, Mathf.Max(22f, detail.GetPreferredValues(note, width - 20f, 200f).y + 5f))));
                return;
            }
            WeatherTraits traits = WeatherPlan.Of(shown);
            int wanted = string.IsNullOrEmpty(traits.exposed) || Weather.intensity01 < 0.2f ? 0 : Weather.exposure01 > 0.5f ? 1 : 2;
            if (wanted == state) return;
            state = wanted;
            detail.text = wanted == 1 ? traits.exposed : wanted == 2 ? "Abrigado" : string.Empty;
            detail.color = wanted == 1 ? UiTheme.accent : UiTheme.good;
            stripe.color = wanted == 1 ? UiTheme.accent : wanted == 2 ? UiTheme.good : UiTheme.info;
            float rows = wanted == 0 ? 0f : Mathf.Max(22f, detail.GetPreferredValues(detail.text, width - 20f, 200f).y + 5f);
            root.sizeDelta = new Vector2(width, height + Mathf.Min(rows, 40f));
        }

        void Explain()
        {
            WeatherSystem system = WeatherSystem.instance;
            double start = system.now.Value.start;
            if (start == explained || system.age < explainDelay) return;
            explained = start;
            if (system.age < explainDelay + 20f) GameEvents.Notify(WeatherPlan.Of(shown).effects, UiTheme.text);
        }
    }
}
