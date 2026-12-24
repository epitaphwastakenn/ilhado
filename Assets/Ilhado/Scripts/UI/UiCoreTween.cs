using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class UiCoreTween : MonoBehaviour
    {
        public float duration = 0.12f;

        RectTransform target;
        CanvasGroup group;
        Vector2 home;
        Vector2 offset;
        float fromAlpha;
        float toAlpha = 1f;
        float delay;
        float elapsed;
        bool running;
        bool entering;
        bool hideAtEnd;

        public bool isRunning => running;
        public Vector2 homePosition => home;
        public bool isShown => gameObject.activeSelf && (running ? entering : group != null && group.alpha > 0.001f);

        public static UiCoreTween Attach(RectTransform rect, float seconds = 0.12f)
        {
            if (!rect.TryGetComponent(out UiCoreTween tween)) tween = rect.gameObject.AddComponent<UiCoreTween>();
            tween.duration = seconds;
            tween.Bind(rect);
            return tween;
        }

        void Bind(RectTransform rect)
        {
            target = rect;
            if (!rect.TryGetComponent(out group)) group = rect.gameObject.AddComponent<CanvasGroup>();
            home = rect.anchoredPosition;
        }

        public void SetHome(Vector2 position)
        {
            bool moved = home != position;
            home = position;
            if (!running && target != null && (moved || target.anchoredPosition != home)) target.anchoredPosition = home;
        }

        public void In(Vector2 from, float wait = 0f)
        {
            if (target == null) return;
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            offset = from;
            fromAlpha = running && !entering ? group.alpha : 0f;
            toAlpha = 1f;
            delay = Mathf.Max(0f, wait);
            elapsed = 0f;
            entering = true;
            hideAtEnd = false;
            running = true;
            group.alpha = fromAlpha;
            group.blocksRaycasts = true;
            group.interactable = true;
            target.anchoredPosition = home + offset;
            enabled = true;
        }

        public void Out(Vector2 to, bool deactivate)
        {
            if (target == null || !gameObject.activeInHierarchy)
            {
                Finish(deactivate);
                return;
            }
            offset = to;
            fromAlpha = group.alpha;
            toAlpha = 0f;
            delay = 0f;
            elapsed = 0f;
            entering = false;
            hideAtEnd = deactivate;
            running = true;
            group.blocksRaycasts = false;
            group.interactable = false;
            enabled = true;
        }

        public void Show()
        {
            if (target == null) return;
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            running = false;
            entering = true;
            group.alpha = 1f;
            group.blocksRaycasts = true;
            group.interactable = true;
            target.anchoredPosition = home;
        }

        public void Hide()
        {
            Finish(true);
        }

        void Finish(bool deactivate)
        {
            running = false;
            entering = false;
            if (group != null)
            {
                group.alpha = 0f;
                group.blocksRaycasts = false;
                group.interactable = false;
            }
            if (target != null) target.anchoredPosition = home;
            if (deactivate && gameObject.activeSelf) gameObject.SetActive(false);
        }

        void Update()
        {
            if (!running)
            {
                enabled = false;
                return;
            }
            float step = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (delay > 0f)
            {
                delay -= step;
                return;
            }
            elapsed += step;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration));
            float inverse = 1f - t;
            float eased = 1f - inverse * inverse * inverse;
            group.alpha = Mathf.Lerp(fromAlpha, toAlpha, eased);
            target.anchoredPosition = entering ? home + offset * (1f - eased) : home + offset * eased;
            if (t < 1f) return;
            running = false;
            enabled = false;
            if (!entering) Finish(hideAtEnd);
        }
    }
}
