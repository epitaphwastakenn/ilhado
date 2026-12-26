using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudBars : MonoBehaviour, IHudElement
    {
        public float width = 372f;
        public float rowHeight = 26f;
        public float rowSpacing = 5f;
        public float lowHealth = 0.3f;
        public float lowNeed = 0.2f;
        public float trailDelay = 0.45f;
        public float trailSpeed = 0.6f;

        class Row
        {
            public RectTransform rect;
            public TextMeshProUGUI label;
            public Image fill;
            public Image trail;
            public Image extra;
            public TextMeshProUGUI value;
            public Color color;
            public int shownValue = int.MinValue;
            public float trailValue = 1f;
            public float trailWait;
            public float displayed = 1f;
        }

        Hud hud;
        RectTransform panel;
        Row health;
        Row food;
        Row water;
        Row stamina;
        Row armor;
        Row guard;
        Vector2 home;
        float shake;
        float clock;
        bool armorShown = true;
        bool guardShown;
        static readonly Color guardColor = new Color(0.47f, 0.92f, 1f, 1f);
        static readonly Color guardRestColor = new Color(0.3f, 0.46f, 0.56f, 1f);
        bool hungerWarned;
        bool thirstWarned;
        PlayerAgent boundPlayer;

        public float height { get; private set; }

        public void Build(Hud owner)
        {
            hud = owner;
            Image background = UiKit.Panel(transform, "Panel", UiTheme.panel, false);
            panel = background.rectTransform;
            home = new Vector2(HudStack.edge, HudStack.edge);
            UiKit.Place(panel, Vector2.zero, Vector2.zero, home, new Vector2(width, 100f));
            UiKit.Outline(panel, UiTheme.border);
            health = CreateRow("Vida", "Vida", UiTheme.health, true);
            health.extra = UiKit.Panel(health.fill.transform.parent, "Extra", UiTheme.temporaryHealth, false);
            health.extra.type = Image.Type.Filled;
            health.extra.fillMethod = Image.FillMethod.Horizontal;
            health.extra.fillOrigin = (int)Image.OriginHorizontal.Left;
            UiKit.Stretch(health.extra.rectTransform, 2f, 2f, 2f, 2f);
            health.fill.transform.SetAsLastSibling();
            food = CreateRow("Comida", "Comida", UiTheme.food, false);
            water = CreateRow("Agua", "Água", UiTheme.water, false);
            stamina = CreateRow("Estamina", "Estamina", UiTheme.stamina, false);
            armor = CreateRow("Protecao", "Proteção", UiTheme.armor, false);
            SetArmorVisible(false);
            armor = CreateRow("Armadura", "Armadura", UiTheme.armor, false);
            guard = CreateRow("Guarda", "Guarda", guardColor, true);
            ShowRows(false, false);
            GameEvents.localDamaged += OnLocalDamaged;
        }

        void OnDestroy()
        {
            GameEvents.localDamaged -= OnLocalDamaged;
        }

        Row CreateRow(string name, string title, Color color, bool trail)
        {
            var row = new Row { color = color };
            row.rect = UiKit.CreateRect(name, panel);
            row.label = UiCoreStyle.Line(UiKit.Label(row.rect, "Label", title, UiTheme.smallSize, UiTheme.textSoft, TextAlignmentOptions.Left));
            UiKit.Place(row.label.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(104f, rowHeight));
            Image barBackground = UiKit.Bar(row.rect, "Bar", color, out row.fill);
            RectTransform barRect = barBackground.rectTransform;
            barRect.anchorMin = new Vector2(0f, 0.5f);
            barRect.anchorMax = new Vector2(1f, 0.5f);
            barRect.pivot = new Vector2(0f, 0.5f);
            barRect.offsetMin = new Vector2(108f, -8f);
            barRect.offsetMax = new Vector2(-62f, 8f);
            if (trail)
            {
                row.trail = UiKit.Panel(barRect, "Trail", new Color(1f, 0.85f, 0.8f, 0.85f), false);
                row.trail.type = Image.Type.Filled;
                row.trail.fillMethod = Image.FillMethod.Horizontal;
                row.trail.fillOrigin = (int)Image.OriginHorizontal.Left;
                UiKit.Stretch(row.trail.rectTransform, 2f, 2f, 2f, 2f);
                row.fill.transform.SetAsLastSibling();
            }
            row.value = UiCoreStyle.Line(UiKit.Label(row.rect, "Value", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Right));
            row.value.fontStyle = FontStyles.Bold;
            UiKit.Place(row.value.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(58f, rowHeight));
            return row;
        }

        void ShowRows(bool withArmor, bool withGuard)
        {
            if (armorShown == withArmor && guardShown == withGuard) return;
            armorShown = withArmor;
            guardShown = withGuard;
            armor.rect.gameObject.SetActive(withArmor);
            guard.rect.gameObject.SetActive(withGuard);
            int count = 4 + (withArmor ? 1 : 0) + (withGuard ? 1 : 0);
            height = 12f * 2f + count * rowHeight + (count - 1) * rowSpacing;
            panel.sizeDelta = new Vector2(width, height);
            Row[] rows = { health, guard, food, water, stamina, armor };
            int place = 0;
            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i] == guard && !withGuard) continue;
                RectTransform rowRect = rows[i].rect;
                rowRect.anchorMin = new Vector2(0f, 1f);
                rowRect.anchorMax = new Vector2(1f, 1f);
                rowRect.pivot = new Vector2(0.5f, 1f);
                rowRect.anchoredPosition = new Vector2(0f, -12f - place++ * (rowHeight + rowSpacing));
                rowRect.sizeDelta = new Vector2(-24f, rowHeight);
            }
        }

        void OnLocalDamaged(DamageInfo info)
        {
            if (info.source == DamageSource.Hunger || info.source == DamageSource.Thirst) return;
            shake = Mathf.Max(shake, Mathf.Clamp(0.12f + info.amount / 120f, 0.12f, 0.35f));
        }

        void Update()
        {
            if (hud == null || !hud.isVisible) return;
            PlayerAgent player = Game.localPlayer;
            PlayerVitals vitals = player != null ? player.vitals : null;
            if (vitals == null) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            clock += dt;
            if (player != boundPlayer)
            {
                boundPlayer = player;
                health.trailValue = 1f;
                hungerWarned = false;
                thirstWarned = false;
            }
            float extra = vitals.isAlive ? vitals.temporaryHealth.Value : 0f;
            float barHealth = Mathf.Max(1f, Mathf.Max(vitals.maxHealth, vitals.health.Value + extra));
            float health01 = Mathf.Clamp01(vitals.health.Value / barHealth);
            float total01 = Mathf.Clamp01((vitals.health.Value + extra) / barHealth);
            float food01 = Mathf.Clamp01(vitals.food.Value / Mathf.Max(1f, vitals.maxFood));
            float water01 = Mathf.Clamp01(vitals.water.Value / Mathf.Max(1f, vitals.maxWater));
            float staminaValue = vitals.currentStamina;
            float stamina01 = Mathf.Clamp01(staminaValue / Mathf.Max(1f, vitals.maxStamina));
            bool alive = vitals.isAlive;
            UpdateRow(health, health01, Mathf.CeilToInt(vitals.health.Value + extra), dt);
            UiKit.Fill(health.extra, Mathf.MoveTowards(health.extra.fillAmount, extra > 0f ? total01 : 0f, dt * 2.5f));
            Color healthText = extra > 0f ? UiTheme.temporaryHealth : UiTheme.text;
            if (health.value.color != healthText) health.value.color = healthText;
            UpdateRow(food, food01, Mathf.CeilToInt(vitals.food.Value), dt);
            UpdateRow(water, water01, Mathf.CeilToInt(vitals.water.Value), dt);
            UpdateRow(stamina, stamina01, Mathf.CeilToInt(staminaValue), dt);
            float armorValue = vitals.shownArmor;
            float guardMax = vitals.hollowMax;
            ShowRows(armorValue > 0.5f, guardMax > 0.5f);
            if (guardShown) UpdateGuard(vitals, guardMax, dt);
            if (armorShown) UpdateRow(armor, Mathf.Clamp01(armorValue / 100f), Mathf.RoundToInt(armorValue), dt, true);
            bool critical = alive && total01 < lowHealth;
            health.fill.color = critical && Mathf.Repeat(clock * 3f, 1f) < 0.5f ? Color.Lerp(health.color, Color.white, 0.4f) : health.color;
            Warn(food, food01, alive);
            Warn(water, water01, alive);
            if (alive) CheckNeeds(food01, water01);
            UpdateShake(dt);
        }

        void UpdateGuard(PlayerVitals vitals, float max, float dt)
        {
            float held = vitals.hollowGuard.Value;
            bool resting = held <= 0f;
            float wait = vitals.hollowWait;
            UpdateRow(guard, resting ? 1f - wait / PlayerVitals.hollowDelay : Mathf.Clamp01(held / max), resting ? -1 : Mathf.CeilToInt(held), dt);
            Color fill = resting ? guardRestColor : guardColor;
            if (guard.fill.color != fill) guard.fill.color = fill;
            if (resting) guard.value.SetText("{0} s", Mathf.CeilToInt(wait));
        }

        void UpdateRow(Row row, float value01, int value, float dt, bool percent = false)
        {
            row.displayed = Mathf.MoveTowards(row.displayed, value01, dt * 2.5f);
            if (Mathf.Abs(row.displayed - value01) > 0.25f) row.displayed = value01;
            UiKit.Fill(row.fill, row.displayed);
            if (row.trail != null)
            {
                if (value01 >= row.trailValue)
                {
                    row.trailValue = value01;
                    row.trailWait = trailDelay;
                }
                else if (row.trailWait > 0f)
                {
                    row.trailWait -= dt;
                }
                else
                {
                    row.trailValue = Mathf.MoveTowards(row.trailValue, value01, dt * trailSpeed);
                }
                UiKit.Fill(row.trail, row.trailValue);
            }
            if (value == row.shownValue) return;
            if (row.trail != null && value < row.shownValue) row.trailWait = trailDelay;
            row.shownValue = value;
            if (percent) row.value.SetText("{0}%", value);
            else row.value.SetText("{0}", value);
        }

        void Warn(Row row, float value01, bool alive)
        {
            bool low = alive && value01 < lowNeed;
            Color target = low ? (Mathf.Repeat(clock * 2f, 1f) < 0.5f ? UiTheme.bad : UiTheme.text) : UiTheme.textSoft;
            if (row.label.color != target) row.label.color = target;
            Color fillColor = value01 <= 0.001f && alive ? UiTheme.bad : row.color;
            if (row.fill.color != fillColor) row.fill.color = fillColor;
        }

        void CheckNeeds(float food01, float water01)
        {
            if (food01 < lowNeed && !hungerWarned)
            {
                hungerWarned = true;
                hud.Notify("Você está com fome.", UiTheme.food);
            }
            else if (food01 > lowNeed + 0.1f)
            {
                hungerWarned = false;
            }
            if (water01 < lowNeed && !thirstWarned)
            {
                thirstWarned = true;
                hud.Notify("Você está com sede.", UiTheme.water);
            }
            else if (water01 > lowNeed + 0.1f)
            {
                thirstWarned = false;
            }
        }

        void UpdateShake(float dt)
        {
            if (shake <= 0f)
            {
                if (panel.anchoredPosition != home) panel.anchoredPosition = home;
                return;
            }
            shake = Mathf.Max(0f, shake - dt);
            float strength = shake * 18f;
            panel.anchoredPosition = home + new Vector2(Random.Range(-strength, strength), Random.Range(-strength, strength));
        }
    }
}
