using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudVehicle : MonoBehaviour, IHudElement
    {
        public float width = 340f;
        public float height = 122f;
        public float hintSeconds = 9f;
        const float hintHeight = 42f;
        const float sideRoom = 404f;

        Hud hud;
        RectTransform panel;
        UiCoreTween tween;
        TextMeshProUGUI nameLabel;
        float hintRoom;
        float extraRoom;
        TextMeshProUGUI speedLabel;
        TextMeshProUGUI unitLabel;
        TextMeshProUGUI extraLabel;
        UiHints hintKeys;
        readonly List<string> hintPairs = new List<string>();
        RectTransform hintPanel;
        UiCoreTween hintTween;
        HudSlot slot;
        HudSlot hintSlot;
        Gauge fuel;
        Gauge body;
        Vehicle shown;
        int shownSpeed = -1;
        int shownSeat = -1;
        string shownExtra;
        string shownHint;
        float hintUntil;
        bool visible;
        bool hinted;

        class Gauge
        {
            public TextMeshProUGUI label;
            public Image fill;
            public Color color;
            public float value = 1f;
        }

        public void Build(Hud owner)
        {
            hud = owner;
            Image background = UiKit.Panel(transform, "Panel", UiTheme.panel, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-HudStack.edge, HudStack.edge), new Vector2(width, height));
            UiKit.Outline(panel, UiTheme.border);
            nameLabel = UiCoreStyle.Line(UiKit.Label(panel, "Name", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.TopLeft));
            nameLabel.fontStyle = FontStyles.Bold;
            nameLabel.enableAutoSizing = true;
            nameLabel.fontSizeMin = 11f;
            nameLabel.fontSizeMax = UiTheme.smallSize;
            UiKit.Stretch(nameLabel.rectTransform, 16f, 16f, 11f, height - 38f);
            extraLabel = UiCoreStyle.Line(UiKit.Label(panel, "Extra", string.Empty, UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.TopRight));
            extraLabel.fontStyle = FontStyles.Bold;
            UiKit.Stretch(extraLabel.rectTransform, 16f, 16f, 11f, height - 38f);
            speedLabel = UiCoreStyle.Line(UiKit.Label(panel, "Speed", "0", UiTheme.titleSize, UiTheme.text, TextAlignmentOptions.BottomRight));
            speedLabel.fontStyle = FontStyles.Bold;
            UiKit.Place(speedLabel.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(10f, 22f), new Vector2(92f, 58f));
            unitLabel = UiCoreStyle.Line(UiKit.Label(panel, "Unit", "km/h", UiTheme.tinySize, UiTheme.textSoft, TextAlignmentOptions.BottomLeft));
            UiKit.Place(unitLabel.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(107f, 32f), new Vector2(46f, 20f));
            fuel = AddGauge("Combustivel", "Gasolina", UiTheme.accent, 50f);
            body = AddGauge("Lataria", "Lataria", UiTheme.armor, 18f);
            tween = UiCoreTween.Attach(panel, 0.14f);
            tween.Hide();
            slot = hud.stack.Add(HudZone.Weapon, panel, 0, UiTheme.gapSmall, tween);
            Image strip = UiKit.Panel(transform, "Hints", UiTheme.panel, false);
            hintPanel = strip.rectTransform;
            UiKit.Place(hintPanel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 112f), new Vector2(760f, hintHeight));
            UiKit.Outline(hintPanel, UiTheme.border, 1f);
            hintKeys = UiHints.Create(hintPanel);
            hintKeys.rectTransform.anchoredPosition = new Vector2(0f, 8f);
            hintTween = UiCoreTween.Attach(hintPanel, 0.18f);
            hintTween.Hide();
            hintSlot = hud.stack.Add(HudZone.Hotbar, hintPanel, 5, UiTheme.gapSmall, hintTween);
        }

        Gauge AddGauge(string name, string title, Color color, float bottom)
        {
            var gauge = new Gauge { color = color };
            gauge.label = UiCoreStyle.Line(UiKit.Label(panel, name + "Label", title, UiTheme.tinySize, UiTheme.textSoft, TextAlignmentOptions.BottomLeft));
            UiKit.Place(gauge.label.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-16f, bottom + 10f), new Vector2(160f, 18f));
            Image back = UiKit.Bar(panel, name, color, out gauge.fill);
            UiKit.Place(back.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-16f, bottom), new Vector2(160f, 9f));
            return gauge;
        }

        void Update()
        {
            PlayerAgent player = Game.localPlayer;
            bool ready = hud != null && hud.isVisible && player != null && player.isAlive && player.seat != null && player.seat.isSeated;
            Vehicle vehicle = ready ? player.seat.vehicle : null;
            Show(vehicle, player);
            slot.Show(vehicle != null, height);
            hintSlot.Show(hinted, hintHeight);
            if (vehicle == null) return;
            FitHints();
            int speed = Mathf.RoundToInt(vehicle.displaySpeed);
            if (speed != shownSpeed)
            {
                shownSpeed = speed;
                speedLabel.SetText("{0}", speed);
            }
            string extra = vehicle.hudStatus;
            if (!ReferenceEquals(extra, shownExtra))
            {
                shownExtra = extra;
                extraLabel.text = extra ?? string.Empty;
                float room = string.IsNullOrEmpty(extra) ? 0f : UiCoreStyle.Measure(extraLabel, extra).x + 16f;
                if (Mathf.Abs(room - extraRoom) > 5f)
                {
                    extraRoom = room;
                    UiKit.Stretch(nameLabel.rectTransform, 16f, 16f + room, 11f, height - 38f);
                }
            }
            Fill(fuel, vehicle.fuel01, 0.15f);
            Fill(body, vehicle.health01, Vehicle.smokeBelow);
            bool hint = Time.unscaledTime < hintUntil && hud.showGameplay;
            if (hint == hinted) return;
            hinted = hint;
            if (hint) hintTween.In(new Vector2(0f, -8f));
            else hintTween.Out(new Vector2(0f, -8f), true);
        }

        void FitHints()
        {
            float room = ((RectTransform)hud.transform).rect.width - sideRoom * 2f - 32f;
            if (Mathf.Abs(room - hintRoom) < 1f) return;
            hintRoom = room;
            float fit = room > 100f ? Mathf.Clamp(room / Mathf.Max(1f, hintKeys.width), 0.7f, 1f) : 1f;
            hintKeys.rectTransform.localScale = new Vector3(fit, fit, 1f);
            hintPanel.sizeDelta = new Vector2(hintKeys.width * fit + 32f, hintHeight);
        }

        void Show(Vehicle vehicle, PlayerAgent player)
        {
            if (vehicle != null && (vehicle != shown || player.seat.index != shownSeat))
            {
                shown = vehicle;
                shownSeat = player.seat.index;
                nameLabel.text = vehicle.displayName;
                shownSpeed = -1;
                shownExtra = null;
                extraLabel.text = string.Empty;
                fuel.value = vehicle.fuel01;
                body.value = vehicle.health01;
                string text = vehicle.SeatHints(player.seat.index);
                if (text != shownHint)
                {
                    shownHint = text;
                    UiHints.Read(text, hintPairs);
                    hintKeys.Set(hintPairs);
                    hintRoom = 0f;
                }
                hintUntil = Time.unscaledTime + hintSeconds;
            }
            bool show = vehicle != null;
            if (show == visible) return;
            visible = show;
            if (show)
            {
                tween.In(new Vector2(30f, 0f));
                return;
            }
            shown = null;
            tween.Out(new Vector2(30f, 0f), true);
            if (!hinted) return;
            hinted = false;
            hintTween.Out(new Vector2(0f, -8f), true);
        }

        void Fill(Gauge gauge, float value, float low)
        {
            gauge.value = Mathf.MoveTowards(gauge.value, value, Time.unscaledDeltaTime * 0.8f);
            gauge.fill.fillAmount = gauge.value;
            bool alarm = value < low;
            bool blink = alarm && Mathf.Repeat(Time.unscaledTime * 2f, 1f) < 0.5f;
            Color tone = alarm ? UiTheme.bad : gauge.color;
            if (gauge.fill.color != tone) gauge.fill.color = tone;
            Color text = blink ? UiTheme.bad : UiTheme.textSoft;
            if (gauge.label.color != text) gauge.label.color = text;
        }
    }
}
