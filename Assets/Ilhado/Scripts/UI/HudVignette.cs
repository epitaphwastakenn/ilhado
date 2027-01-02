using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudVignette : MonoBehaviour, IHudElement, IHudLayer
    {
        public float lowHealth = 0.3f;
        public float indicatorRadius = 180f;
        public float indicatorTime = 1.4f;
        public int indicatorCount = 4;

        static readonly Color hurtColor = new Color(0.85f, 0.05f, 0.04f, 1f);
        static readonly Color healColor = new Color(0.3f, 0.95f, 0.4f, 1f);
        static readonly Color guardColor = new Color(0.3f, 0.82f, 1f, 1f);

        class Indicator
        {
            public RectTransform pivot;
            public Image image;
            public Vector3 direction;
            public float timer;
        }

        Hud hud;
        Image hurt;
        Image heal;
        Image guard;
        Indicator[] indicators;
        float flash;
        float healFlash;
        float guardFlash;
        float clock;
        float lastHealth = -1f;
        PlayerAgent boundPlayer;

        public bool isEmpty
        {
            get
            {
                if (hurt.enabled || heal.enabled || guard.enabled || guardFlash > 0f) return false;
                for (int i = 0; i < indicators.Length; i++) if (indicators[i].timer > 0f) return false;
                return true;
            }
        }

        public void Build(Hud owner)
        {
            hud = owner;
            hurt = UiKit.Panel(transform, "Hurt", hurtColor, false);
            hurt.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(hurt.rectTransform);
            hurt.enabled = false;
            heal = UiKit.Panel(transform, "Heal", healColor, false);
            heal.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(heal.rectTransform);
            heal.enabled = false;
            guard = UiKit.Panel(transform, "Guard", guardColor, false);
            guard.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(guard.rectTransform);
            guard.enabled = false;
            indicators = new Indicator[Mathf.Max(1, indicatorCount)];
            for (int i = 0; i < indicators.Length; i++)
            {
                var indicator = new Indicator();
                indicator.pivot = UiKit.CreateRect("Direction" + i, transform);
                UiKit.Place(indicator.pivot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                indicator.image = UiKit.Panel(indicator.pivot, "Arc", hurtColor, false);
                indicator.image.sprite = UiCoreStyle.arcSprite;
                UiKit.Place(indicator.image.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(0f, indicatorRadius), new Vector2(200f, 60f));
                indicator.image.enabled = false;
                indicators[i] = indicator;
            }
            GameEvents.localDamaged += OnLocalDamaged;
            GameEvents.guardStruck += OnGuardStruck;
        }

        void OnDestroy()
        {
            GameEvents.localDamaged -= OnLocalDamaged;
            GameEvents.guardStruck -= OnGuardStruck;
        }

        public void Clear()
        {
            flash = 0f;
            healFlash = 0f;
            guardFlash = 0f;
            if (indicators == null) return;
            for (int i = 0; i < indicators.Length; i++)
            {
                indicators[i].timer = 0f;
                indicators[i].image.enabled = false;
            }
        }

        void OnLocalDamaged(DamageInfo info)
        {
            if (hud == null || !hud.isVisible) return;
            bool slow = info.source == DamageSource.Hunger || info.source == DamageSource.Thirst || info.source == DamageSource.Poison || info.source == DamageSource.Frost || info.source == DamageSource.Drown || info.source == DamageSource.Radiation || info.source == DamageSource.Fire || info.source == DamageSource.Volcano && info.amount < 20f;
            bool windy = info.source == DamageSource.Tornado;
            float strength = windy ? 0.13f : slow ? 0.22f : Mathf.Clamp(0.32f + info.amount / 45f, 0.32f, 0.85f);
            flash = Mathf.Max(flash, strength);
            if (slow || windy || info.source == DamageSource.Fall) return;
            Point(info.direction, hurtColor);
        }

        void OnGuardStruck(Vector3 direction, HollowGuardEvent what)
        {
            if (hud == null || !hud.isVisible) return;
            guardFlash = Mathf.Max(guardFlash, what == HollowGuardEvent.Broken ? 0.75f : what == HollowGuardEvent.Ready ? 0.34f : 0.42f);
            if (what != HollowGuardEvent.Ready) Point(direction, guardColor);
        }

        void Point(Vector3 direction, Color color)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;
            Indicator slot = indicators[0];
            for (int i = 0; i < indicators.Length; i++)
            {
                if (indicators[i].timer < slot.timer) slot = indicators[i];
            }
            slot.direction = -direction.normalized;
            slot.timer = indicatorTime;
            slot.image.color = color;
            slot.image.enabled = true;
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            clock += dt;
            PlayerAgent player = Game.localPlayer;
            PlayerVitals vitals = player != null ? player.vitals : null;
            bool visible = hud != null && hud.isVisible && vitals != null;
            if (player != boundPlayer)
            {
                boundPlayer = player;
                lastHealth = -1f;
            }
            float pulse = 0f;
            if (visible)
            {
                float health = vitals.effectiveHealth;
                float health01 = Mathf.Clamp01(health / Mathf.Max(1f, vitals.maxHealth));
                if (vitals.isAlive && health01 < lowHealth)
                {
                    float danger = 1f - health01 / Mathf.Max(0.01f, lowHealth);
                    pulse = (0.18f + 0.25f * danger) * (0.65f + 0.35f * Mathf.Sin(clock * 6f));
                }
                float body = health - vitals.hollowGuard.Value;
                if (lastHealth >= 0f && body > lastHealth + 4f && vitals.isAlive) healFlash = Mathf.Max(healFlash, 0.3f);
                lastHealth = body;
            }
            flash = Mathf.MoveTowards(flash, 0f, dt * 1.8f);
            healFlash = Mathf.MoveTowards(healFlash, 0f, dt * 1.2f);
            guardFlash = Mathf.MoveTowards(guardFlash, 0f, dt * 1.5f);
            SetAlpha(hurt, visible ? Mathf.Clamp01(Mathf.Max(flash, pulse)) : 0f);
            SetAlpha(heal, visible ? healFlash : 0f);
            SetAlpha(guard, visible ? guardFlash : 0f);
            UpdateIndicators(player, visible, dt);
        }

        void UpdateIndicators(PlayerAgent player, bool visible, float dt)
        {
            float heading = 0f;
            if (visible) heading = HudProjection.Heading(HudProjection.LocalCamera(), player);
            for (int i = 0; i < indicators.Length; i++)
            {
                Indicator indicator = indicators[i];
                if (indicator.timer <= 0f) continue;
                indicator.timer -= dt;
                if (!visible || indicator.timer <= 0f)
                {
                    indicator.timer = 0f;
                    indicator.image.enabled = false;
                    continue;
                }
                float bearing = Mathf.Atan2(indicator.direction.x, indicator.direction.z) * Mathf.Rad2Deg;
                float relative = Mathf.DeltaAngle(heading, bearing);
                indicator.pivot.localRotation = Quaternion.Euler(0f, 0f, -relative);
                float alpha = Mathf.Clamp01(indicator.timer / indicatorTime * 1.5f);
                indicator.image.canvasRenderer.SetAlpha(alpha * 0.9f);
            }
        }

        static void SetAlpha(Image image, float alpha)
        {
            bool show = alpha > 0.004f;
            if (image.enabled != show) image.enabled = show;
            if (show) image.canvasRenderer.SetAlpha(alpha);
        }
    }
}
