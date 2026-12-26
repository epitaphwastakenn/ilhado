using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(60)]
    [DisallowMultipleComponent]
    public class MagicHalo : MonoBehaviour
    {
        const float fillRange = 3f;

        static readonly Vector3 worldSpot = new Vector3(0.35f, 0.4f, 0.95f);
        static readonly Vector3 fillSpot = new Vector3(-0.2f, 0.42f, -0.55f);

        public float fill = 0.5f;

        Light lamp;
        Camera viewCamera;
        Transform eye;
        Color tone;
        float level;
        float reach;
        bool filling;

        void Awake() => lamp = GetComponent<Light>();

        void OnEnable() => RenderPipelineManager.beginCameraRendering += OnBeginCamera;

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            filling = false;
        }

        public void Hide()
        {
            if (lamp.enabled) lamp.enabled = false;
        }

        public void Shine(Transform view, Camera hands, Color color, float intensity, float range)
        {
            eye = view;
            viewCamera = hands;
            tone = color;
            level = intensity;
            reach = range;
            if (!lamp.enabled) lamp.enabled = true;
            filling = true;
            Fill(false);
        }

        void OnBeginCamera(ScriptableRenderContext context, Camera view)
        {
            if (lamp.enabled && eye != null) Fill(viewCamera != null && view == viewCamera);
        }

        void Fill(bool hands)
        {
            if (hands == filling) return;
            filling = hands;
            lamp.color = hands ? Color.Lerp(tone, Color.white, 0.86f) : tone;
            lamp.intensity = hands ? fill + 0.1f * level : level;
            lamp.range = hands ? fillRange : reach;
            transform.position = eye.position + eye.rotation * (hands ? fillSpot : worldSpot);
        }
    }
}
