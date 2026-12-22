using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class MenuButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        public float animationTime = 0.1f;
        public float accentWidth = 4f;
        public bool pinned;
        public Graphic icon;

        Color restColor = UiTheme.text;
        Button button;
        TextMeshProUGUI caption;
        RectTransform captionRect;
        RectTransform accent;
        Vector2 captionMin;
        Vector2 captionMax;
        float slide;
        float blend;
        bool hovered;
        bool selected;
        bool interactable = true;
        bool ready;

        public void Setup(Button target, TextMeshProUGUI label, float slideDistance)
        {
            button = target;
            caption = label;
            slide = slideDistance;
            if (caption != null)
            {
                captionRect = caption.rectTransform;
                captionMin = captionRect.offsetMin;
                captionMax = captionRect.offsetMax;
            }
            Image bar = UiKit.Panel(transform, "Accent", UiTheme.accent, false);
            accent = bar.rectTransform;
            accent.anchorMin = new Vector2(0f, 0f);
            accent.anchorMax = new Vector2(0f, 1f);
            accent.pivot = new Vector2(0f, 0.5f);
            accent.anchoredPosition = Vector2.zero;
            accent.sizeDelta = Vector2.zero;
            if (button != null) button.onClick.AddListener(PlayClick);
            ready = true;
            Apply();
        }

        public void SetColor(Color color)
        {
            restColor = color;
            if (ready) Apply();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            if (button == null || !button.IsInteractable() || UiCoreStyle.IsEditingText()) return;
            EventSystem system = EventSystem.current;
            if (system == null || system.currentSelectedGameObject == gameObject) return;
            Sfx.Play(SfxId.UiMove, 0.25f, 1.1f);
            UiCoreStyle.Select(button);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            UiCoreStyle.Unhover(gameObject);
        }

        public void OnSelect(BaseEventData eventData)
        {
            selected = true;
            if (eventData is AxisEventData) Sfx.Play(SfxId.UiMove, 0.25f, 1.1f);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            selected = false;
        }

        void OnDisable()
        {
            hovered = false;
            selected = false;
            blend = 0f;
            if (ready) Apply();
        }

        void Update()
        {
            if (!ready || button == null) return;
            bool canUse = button.IsInteractable();
            float target = canUse && (hovered || selected || pinned) ? 1f : 0f;
            if (canUse == interactable && Mathf.Approximately(blend, target)) return;
            interactable = canUse;
            blend = Mathf.MoveTowards(blend, target, Mathf.Min(Time.unscaledDeltaTime, 0.05f) / Mathf.Max(0.01f, animationTime));
            Apply();
        }

        void Apply()
        {
            float eased = blend * blend * (3f - 2f * blend);
            if (accent != null) accent.sizeDelta = new Vector2(accentWidth * eased, 0f);
            if (captionRect != null && slide > 0f)
            {
                var shift = new Vector2(slide * eased, 0f);
                captionRect.offsetMin = captionMin + shift;
                captionRect.offsetMax = captionMax + shift;
            }
            Color color = interactable ? restColor : UiTheme.textDim;
            if (caption != null) caption.color = color;
            if (icon != null) icon.color = color;
        }

        void PlayClick()
        {
            Sfx.Play(SfxId.UiConfirm, 0.45f);
        }
    }
}
