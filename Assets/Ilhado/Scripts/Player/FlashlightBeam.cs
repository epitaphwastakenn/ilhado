using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(60)]
    [DisallowMultipleComponent]
    public class FlashlightBeam : MonoBehaviour
    {
        const float sideAngle = 9f;
        const float remoteInterval = 0.12f;
        const float setback = 0.35f;

        public Light beam;
        public Renderer lens;
        public Camera viewModelCamera;
        public float level = 1.1f;
        public float exponent = 2f;
        public float minIntensity = 0.1f;
        public float maxIntensity = 130f;
        public float viewModelIntensity = 0.5f;
        public Vector3 viewModelOffset = new Vector3(-0.1f, 0.4f, -0.9f);
        public float shadowDistance = 45f;
        public float sharpness = 9f;

        float current;
        float goal;
        float timer;
        bool wasLit;
        bool dimmed;
        Vector3 home;

        void Awake()
        {
            home = transform.localPosition;
        }

        void OnEnable()
        {
            if (viewModelCamera != null) RenderPipelineManager.beginCameraRendering += OnBeginCamera;
        }

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            Dim(false);
        }

        void LateUpdate()
        {
            Dim(false);
            bool lit = beam != null && beam.enabled;
            if (lens != null && lens.enabled != lit) lens.enabled = lit;
            if (!lit)
            {
                wasLit = false;
                return;
            }
            timer -= Time.deltaTime;
            if (!wasLit || viewModelCamera != null || timer <= 0f)
            {
                timer = remoteInterval;
                goal = Mathf.Clamp(level * Mathf.Pow(Reach(), exponent), minIntensity, maxIntensity);
                if (viewModelCamera == null) UpdateShadows();
            }
            current = wasLit ? Mathf.Lerp(current, goal, 1f - Mathf.Exp(-sharpness * Time.deltaTime)) : goal;
            wasLit = true;
            beam.intensity = current;
        }

        float Reach()
        {
            float center = Distance(Quaternion.identity);
            float nearest = center;
            nearest = Mathf.Min(nearest, Distance(Quaternion.Euler(0f, sideAngle, 0f)));
            nearest = Mathf.Min(nearest, Distance(Quaternion.Euler(0f, -sideAngle, 0f)));
            nearest = Mathf.Min(nearest, Distance(Quaternion.Euler(sideAngle, 0f, 0f)));
            return Mathf.Lerp(nearest, center, 0.45f);
        }

        float Distance(Quaternion offset)
        {
            Vector3 direction = transform.rotation * (offset * Vector3.forward);
            float range = beam.range;
            Vector3 origin = transform.position - transform.forward * setback;
            return Physics.Raycast(origin, direction, out RaycastHit hit, range + setback, Layers.groundMask | Layers.enemyMask | Layers.bossMask, QueryTriggerInteraction.Ignore) ? Mathf.Max(0.05f, hit.distance - setback) : range;
        }

        void UpdateShadows()
        {
            PlayerAgent viewer = Game.localPlayer;
            bool near = viewer == null || (viewer.transform.position - transform.position).sqrMagnitude < shadowDistance * shadowDistance;
            LightShadows wanted = near ? LightShadows.Hard : LightShadows.None;
            if (beam.shadows != wanted) beam.shadows = wanted;
        }

        void OnBeginCamera(ScriptableRenderContext context, Camera view)
        {
            if (beam == null || !beam.enabled) return;
            Dim(view == viewModelCamera);
        }

        void Dim(bool dim)
        {
            if (dim == dimmed || beam == null) return;
            dimmed = dim;
            beam.intensity = dim ? viewModelIntensity : current;
            transform.localPosition = dim ? home + viewModelOffset : home;
        }
    }
}
