using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudFishing : MonoBehaviour, IHudElement, IHudLayer
    {
        static readonly Color zoneColor = new Color(0.4f, 0.88f, 0.5f, 0.55f);
        static readonly Color zoneLitColor = new Color(0.55f, 1f, 0.62f, 0.95f);
        static readonly Color snapColor = new Color(0.95f, 0.3f, 0.27f, 0.75f);
        static readonly Color slackColor = new Color(0.45f, 0.62f, 0.78f, 0.35f);
        static readonly Color waterColor = new Color(0.1f, 0.34f, 0.46f, 0.95f);
        static readonly Color deepColor = new Color(0.04f, 0.17f, 0.27f, 1f);
        static readonly Color shadowFish = new Color(0.02f, 0.08f, 0.13f, 1f);
        static readonly Vector2 size = new Vector2(560f, 156f);
        const float side = 16f;
        const float barHeight = 22f;
        const float trackHeight = 42f;
        const float fishEdge = 34f;

        readonly List<string> pairs = new List<string>();
        Hud hud;
        HudSlot slot;
        CanvasGroup group;
        RectTransform panel;
        RectTransform bar;
        RectTransform zone;
        RectTransform needle;
        RectTransform fish;
        RectTransform thread;
        Image zoneImage;
        Image needleImage;
        Image fishImage;
        Image snapImage;
        TextMeshProUGUI title;
        TextMeshProUGUI away;
        UiHints keys;
        ItemDefinition shownFish;
        FishFight shownFight;
        float fishAt;
        float lit;
        int shownMeters = -1;
        int shownMood = -1;
        int bindings = -1;

        public bool isEmpty => group.alpha <= 0f;
        public bool isShown => group != null && group.alpha > 0.5f;

        public void Build(Hud owner)
        {
            hud = owner;
            Image background = UiKit.Panel(transform, "Fishing", UiTheme.panel, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, size);
            slot = hud.stack.Add(HudZone.Hotbar, panel, 4);
            UiKit.Outline(panel, UiTheme.border, 1f);
            group = panel.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            title = UiCoreStyle.Line(UiKit.Label(panel, "Title", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Left));
            title.fontStyle = FontStyles.Bold;
            UiKit.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(side, -8f), new Vector2(430f, 26f));
            away = UiCoreStyle.Line(UiKit.Label(panel, "Away", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Right));
            UiKit.Place(away.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-side, -8f), new Vector2(90f, 26f));
            BuildTrack();
            BuildBar();
            keys = UiHints.Create(panel);
            keys.rectTransform.anchoredPosition = new Vector2(0f, 9f);
        }

        void BuildTrack()
        {
            Image water = UiKit.Panel(panel, "Water", waterColor, false);
            UiKit.Place(water.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(size.x - side * 2f, trackHeight));
            water.gameObject.AddComponent<RectMask2D>();
            Image deep = UiKit.Panel(water.transform, "Deep", deepColor, false);
            deep.sprite = UiCoreStyle.horizontalFadeSprite;
            UiKit.Stretch(deep.rectTransform);
            Image string01 = UiKit.Panel(water.transform, "Thread", new Color(0.9f, 0.95f, 1f, 0.75f), false);
            thread = string01.rectTransform;
            UiKit.Place(thread, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(10f, 2f));
            fishImage = UiKit.Icon(water.transform, "Fish", null);
            fishImage.color = shadowFish;
            fish = fishImage.rectTransform;
            UiKit.Place(fish, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(72f, 36f));
        }

        void BuildBar()
        {
            Image back = UiKit.Panel(panel, "Tension", UiTheme.barBackground, false);
            bar = back.rectTransform;
            UiKit.Place(bar, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -86f), new Vector2(size.x - side * 2f, barHeight));
            Image slackImage = UiKit.Panel(bar, "Slack", slackColor, false);
            Span(slackImage.rectTransform, 0f, 0.08f);
            snapImage = UiKit.Panel(bar, "Snap", snapColor, false);
            Span(snapImage.rectTransform, 0.87f, 1f);
            zoneImage = UiKit.Panel(bar, "Zone", zoneColor, false);
            zone = zoneImage.rectTransform;
            UiKit.Outline(bar, UiTheme.border, 1f);
            needleImage = UiKit.Panel(bar, "Needle", Color.white, false);
            needle = needleImage.rectTransform;
            needle.pivot = new Vector2(0.5f, 0.5f);
            needle.sizeDelta = new Vector2(6f, 10f);
        }

        static void Span(RectTransform rect, float from, float to)
        {
            rect.anchorMin = new Vector2(from, 0f);
            rect.anchorMax = new Vector2(to, 1f);
            rect.offsetMin = new Vector2(0f, 2f);
            rect.offsetMax = new Vector2(0f, -2f);
        }

        void Update()
        {
            if (hud == null || !hud.isVisible) return;
            PlayerAgent player = Game.localPlayer;
            FishFight fight = hud.showGameplay && player != null && player.isAlive && FishingRod.isActive ? FishingRod.fight : null;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            float shown = Mathf.MoveTowards(group.alpha, fight != null ? 1f : 0f, dt * (fight != null ? 8f : 4f));
            if (shown != group.alpha) group.alpha = shown;
            slot.Show(shown > 0f, size.y);
            if (fight == null) return;
            if (bindings != GameInput.bindingsVersion) Write();
            if (fight != shownFight)
            {
                shownFight = fight;
                fishAt = fight.progress01;
            }
            ShowBar(fight, dt);
            ShowTrack(fight, dt);
            ShowWords(fight);
        }

        void ShowBar(FishFight fight, float dt)
        {
            lit = Mathf.MoveTowards(lit, fight.inZone ? 1f : 0f, dt * 8f);
            zoneImage.color = Color.Lerp(zoneColor, zoneLitColor, lit);
            Span(zone, fight.zoneCenter - fight.zoneHalf, fight.zoneCenter + fight.zoneHalf);
            bool danger = fight.tension > 0.87f;
            float shake = danger ? Mathf.Sin(Time.unscaledTime * 60f) * 2f : 0f;
            needle.anchorMin = new Vector2(fight.tension, 0f);
            needle.anchorMax = new Vector2(fight.tension, 1f);
            needle.anchoredPosition = new Vector2(shake, 0f);
            snapImage.color = danger && Mathf.Repeat(Time.unscaledTime * 7f, 1f) < 0.5f ? Color.white : snapColor;
        }

        void ShowTrack(FishFight fight, float dt)
        {
            ItemDefinition item = FishingRod.hooked;
            if (item != shownFish)
            {
                shownFish = item;
                fishImage.sprite = item != null && item.icon != null ? item.icon : UiKit.whiteSprite;
            }
            float width = size.x - side * 2f;
            fishAt = Mathf.Lerp(fishAt, fight.progress01, 1f - Mathf.Exp(-dt * 10f));
            float x = Mathf.Lerp(width - fishEdge - 6f, fishEdge, fishAt);
            float pace = fight.running ? 26f : 7f;
            float y = Mathf.Sin(Time.unscaledTime * pace) * (fight.running ? 4f : 2f);
            fish.anchoredPosition = new Vector2(x, y);
            fish.localScale = new Vector3(fight.running ? -1f : 1f, 1f, 1f);
            fish.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.unscaledTime * pace + 1f) * (fight.running ? 9f : 3f));
            fishImage.color = fight.running ? Color.Lerp(shadowFish, UiTheme.bad, 0.6f) : shadowFish;
            Vector2 end = new Vector2(Mathf.Max(4f, x - fishEdge * 0.9f), y);
            var start = new Vector2(0f, trackHeight * 0.36f);
            Vector2 way = end - start;
            thread.anchoredPosition = start;
            thread.sizeDelta = new Vector2(way.magnitude, 2f);
            thread.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
        }

        void ShowWords(FishFight fight)
        {
            int mood = fight.tension > 0.87f ? 3 : fight.running ? 2 : fight.slack01 > 0.2f ? 1 : fight.inZone ? 4 : 0;
            if (mood != shownMood)
            {
                shownMood = mood;
                title.text = mood == 3 ? "A linha vai arrebentar: solte!" : mood == 2 ? "Ele está correndo: solte!" : mood == 1 ? "Linha frouxa: puxe!" : mood == 4 ? "Isso, continue assim!" : "Mantenha na zona verde";
                title.color = mood == 2 || mood == 3 ? UiTheme.bad : mood == 1 ? UiTheme.accent : mood == 4 ? UiTheme.good : UiTheme.text;
            }
            int meters = Mathf.Max(0, Mathf.CeilToInt(fight.gap - FishFight.landGap));
            if (meters == shownMeters) return;
            shownMeters = meters;
            away.text = meters + " m";
        }

        void Write()
        {
            bindings = GameInput.bindingsVersion;
            pairs.Clear();
            pairs.Add(GameInput.FireLabel());
            pairs.Add("segure para puxar, solte para aliviar");
            keys.Set(pairs);
        }
    }
}
