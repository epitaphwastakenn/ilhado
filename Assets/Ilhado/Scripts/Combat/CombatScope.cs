using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class CombatScope : MonoBehaviour
    {
        public int sortingOrder = 5;
        public float sideWidth = 4000f;
        public float punchPerDegree = 0.011f;
        public float maxPunch = 0.16f;
        public float punchDecay = 8f;

        Canvas canvas;
        CanvasGroup group;
        float blend = -1f;
        RectTransform lens;
        float punch;

        public static CombatScope Create(Sprite sprite)
        {
            var go = new GameObject("ScopeOverlay");
            var scope = go.AddComponent<CombatScope>();
            scope.Build(sprite);
            return scope;
        }

        void Build(Sprite sprite)
        {
            canvas = UiKit.CreateCanvas("ScopeCanvas", sortingOrder, transform);
            group = canvas.gameObject.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;
            var root = (RectTransform)canvas.transform;
            Image glass = UiKit.Icon(root, "Lens", sprite);
            glass.preserveAspect = true;
            RectTransform lensRect = glass.rectTransform;
            lens = lensRect;
            lensRect.anchorMin = new Vector2(0.5f, 0f);
            lensRect.anchorMax = new Vector2(0.5f, 1f);
            lensRect.pivot = new Vector2(0.5f, 0.5f);
            lensRect.anchoredPosition = Vector2.zero;
            lensRect.sizeDelta = Vector2.zero;
            var fitter = glass.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
            fitter.aspectRatio = 1f;
            Side(lensRect, "Left", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 0.5f));
            Side(lensRect, "Right", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0.5f));
            SetBlend(0f);
        }

        public void Punch(float degrees)
        {
            punch = Mathf.Min(maxPunch, punch + degrees * punchPerDegree);
        }

        void LateUpdate()
        {
            if (lens == null || punch <= 0f) return;
            punch *= Mathf.Exp(-punchDecay * Time.deltaTime);
            if (punch < 0.001f) punch = 0f;
            lens.localScale = new Vector3(1f + punch, 1f + punch, 1f);
        }

        void Side(RectTransform parent, string sideName, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
        {
            Image panel = UiKit.Panel(parent, sideName, Color.black, false);
            RectTransform rect = panel.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(sideWidth, 0f);
        }

        public void SetBlend(float value)
        {
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(value, blend) || group == null || canvas == null) return;
            blend = value;
            group.alpha = value;
            bool visible = value > 0.001f;
            if (canvas.enabled != visible) canvas.enabled = visible;
        }
    }
}
