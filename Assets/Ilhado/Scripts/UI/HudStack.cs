using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum HudZone
    {
        Alerts,
        Hotbar,
        Vitals,
        Weapon
    }

    public class HudSlot
    {
        public HudZone zone;
        public RectTransform rect;
        public UiCoreTween tween;
        public int order;
        public float height;
        public float gap;
        public bool shown;
        public int turn;
        public bool wants;
        public bool granted;
        public float offset;
        public bool placed;

        public void Show(bool visible, float size)
        {
            shown = visible;
            height = size;
        }
    }

    public class HudStack : MonoBehaviour, IHudElement
    {
        public const float edge = 24f;
        const float follow = 14f;
        const float alertsTop = 130f;
        const float hotbarTop = 106f;

        readonly List<HudSlot>[] zones = { new List<HudSlot>(), new List<HudSlot>(), new List<HudSlot>(), new List<HudSlot>() };
        readonly List<HudSlot> speakers = new List<HudSlot>();
        Hud hud;

        public void Build(Hud owner) => hud = owner;

        public HudSlot Add(HudZone zone, RectTransform rect, int order, float gap = UiTheme.gapSmall, UiCoreTween tween = null)
        {
            var slot = new HudSlot { zone = zone, rect = rect, order = order, gap = gap, tween = tween };
            List<HudSlot> list = zones[(int)zone];
            int index = 0;
            while (index < list.Count && list[index].order <= order) index++;
            list.Insert(index, slot);
            return slot;
        }

        public HudSlot AddAlert(RectTransform rect, int turn, UiCoreTween tween = null)
        {
            HudSlot slot = Add(HudZone.Alerts, rect, 50 - turn, UiTheme.gap, tween);
            slot.turn = turn;
            speakers.Add(slot);
            return slot;
        }

        public bool Claim(HudSlot slot, bool wants)
        {
            slot.wants = wants;
            HudSlot best = null;
            for (int i = 0; i < speakers.Count; i++)
            {
                HudSlot other = speakers[i];
                if (other.wants && (best == null || other.turn > best.turn)) best = other;
            }
            for (int i = 0; i < speakers.Count; i++) speakers[i].granted = speakers[i] == best;
            return slot.granted;
        }

        float Base(HudZone zone)
        {
            switch (zone)
            {
                case HudZone.Alerts: return alertsTop;
                case HudZone.Hotbar: return hotbarTop;
                case HudZone.Vitals: return hud.bars != null ? edge + hud.bars.height + UiTheme.gapSmall : edge;
                default: return hud.weaponPanel != null && hud.weaponPanel.visibleHeight > 0f ? edge + hud.weaponPanel.visibleHeight + UiTheme.gapSmall : edge;
            }
        }

        void LateUpdate()
        {
            if (hud == null) return;
            float blend = 1f - Mathf.Exp(-follow * Mathf.Min(Time.unscaledDeltaTime, 0.1f));
            for (int zone = 0; zone < zones.Length; zone++)
            {
                List<HudSlot> list = zones[zone];
                float offset = Base((HudZone)zone);
                float sign = zone == (int)HudZone.Alerts ? -1f : 1f;
                for (int i = 0; i < list.Count; i++)
                {
                    HudSlot slot = list[i];
                    if (!slot.shown)
                    {
                        slot.placed = false;
                        continue;
                    }
                    slot.offset = slot.placed ? Mathf.Lerp(slot.offset, offset, blend) : offset;
                    if (Mathf.Abs(slot.offset - offset) < 0.5f) slot.offset = offset;
                    slot.placed = true;
                    Move(slot, slot.offset * sign);
                    offset += slot.height + slot.gap;
                }
            }
        }

        static void Move(HudSlot slot, float y)
        {
            if (slot.tween != null)
            {
                slot.tween.SetHome(new Vector2(slot.tween.homePosition.x, y));
                return;
            }
            Vector2 at = slot.rect.anchoredPosition;
            if (!Mathf.Approximately(at.y, y)) slot.rect.anchoredPosition = new Vector2(at.x, y);
        }
    }
}
