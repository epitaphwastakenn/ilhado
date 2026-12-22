using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [DefaultExecutionOrder(60)]
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class FlashlightBeam : MonoBehaviour
    {
        const int shadowedRemotes = 3;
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

        static readonly List<FlashlightBeam> remotes = new List<FlashlightBeam>();

        float current;
        float goal;
        float timer;
        float viewerDistance;
        bool wasLit;
        bool dimmed;
        Vector3 home;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => remotes.Clear();

        void Awake()
        {
            home = transform.localPosition;
            if (viewModelCamera == null && beam != null) beam.GetUniversalAdditionalLightData().additionalLightsShadowResolutionTier = UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierMedium;
        }

        void OnEnable()
        {
            if (viewModelCamera != null) RenderPipelineManager.beginCameraRendering += OnBeginCamera;
            else remotes.Add(this);
        }

        void OnDisable()
        {
            remotes.Remove(this);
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
            viewerDistance = viewer == null ? 0f : Vector3.Distance(viewer.transform.position, transform.position);
            int closer = 0;
            for (int i = 0; i < remotes.Count; i++)
            {
                FlashlightBeam other = remotes[i];
                if (other != this && other.wasLit && other.viewerDistance < viewerDistance) closer++;
            }
            LightShadows wanted = viewerDistance < shadowDistance && closer < shadowedRemotes ? LightShadows.Hard : LightShadows.None;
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
