using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class LevelPulse : MonoBehaviour
    {
        const float duration = 0.5f;

        Image flash;
        RectTransform ring;
        Image[] edges;
        float elapsed;

        public static void Play(ItemView view)
        {
            if (view == null || !view.isActiveAndEnabled) return;
            if (!view.TryGetComponent(out LevelPulse pulse))
            {
                pulse = view.gameObject.AddComponent<LevelPulse>();
                pulse.Build(view.rectTransform);
            }
            pulse.elapsed = 0f;
            pulse.Show(true);
            pulse.enabled = true;
            pulse.Apply(0f);
        }

        void Build(RectTransform parent)
        {
            flash = UiKit.Panel(parent, "Brilho", Color.clear, false);
            UiKit.Stretch(flash.rectTransform);
            ring = UiKit.CreateRect("Anel", parent);
            UiKit.Stretch(ring);
            UiKit.Outline(ring, UiTheme.accent, 3f);
            edges = ring.GetComponentsInChildren<Image>(true);
        }

        void Show(bool visible)
        {
            if (flash.gameObject.activeSelf != visible) flash.gameObject.SetActive(visible);
            if (ring.gameObject.activeSelf != visible) ring.gameObject.SetActive(visible);
        }

        void OnDisable()
        {
            if (flash != null) Show(false);
            enabled = false;
        }

        void Update()
        {
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (elapsed >= duration)
            {
                Show(false);
                enabled = false;
                return;
            }
            Apply(elapsed / duration);
        }

        void Apply(float progress)
        {
            float fade = 1f - progress;
            Color color = UiTheme.accent;
            flash.color = new Color(color.r, color.g, color.b, 0.6f * fade * fade);
            float grow = 1f + 0.45f * (1f - fade * fade * fade);
            ring.localScale = new Vector3(grow, grow, 1f);
            for (int i = 0; i < edges.Length; i++) edges[i].color = new Color(color.r, color.g, color.b, fade);
        }
    }
}
