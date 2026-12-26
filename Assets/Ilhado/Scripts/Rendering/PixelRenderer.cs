using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Ilhado
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public class PixelRenderer : MonoBehaviour
    {
        public Camera sourceCamera;
        public Camera fallbackCamera;
        public RawImage display;
        public Camera screenCamera;
        public int[] presetHeights = { 540, 360, 270, 0 };
        public string[] presetLabels = { "Suave", "Médio", "Forte", "Desligado" };
        public int presetIndex;
        public bool presetHotkey = true;

        Camera boundCamera;
        int notifiedScale;
        int notifiedWidth;
        int notifiedHeight;

        public int pixelScale { get; private set; } = 1;
        public int renderWidth { get; private set; } = 1;
        public int renderHeight { get; private set; } = 1;
        public RenderTexture target { get; private set; }
        public int targetHeight => CurrentTargetHeight();
        public string presetName => targetHeight > 0 ? renderHeight + "p" : "Nativa";
        public string presetLabel => presetLabels != null && presetIndex >= 0 && presetIndex < presetLabels.Length ? presetLabels[presetIndex] : presetName;
        public Vector2 canvasSize => new Vector2(Mathf.Max(1, Screen.width) / (float)pixelScale, Mathf.Max(1, Screen.height) / (float)pixelScale);

        public event System.Action changed;

        void Awake()
        {
            Game.pixels = this;
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                enabled = false;
                return;
            }
            int saved = GameSettings.pixelPreset;
            if (presetHeights != null && saved >= 0 && saved < presetHeights.Length) presetIndex = saved;
            UpdateMetrics();
        }

        void OnEnable()
        {
            if (screenCamera != null) screenCamera.enabled = true;
            RenderPipelineManager.beginContextRendering += OnBeginContext;
        }

        void Start()
        {
            FindCamera();
            Refresh();
        }

        void Update()
        {
            if (presetHotkey && !UiFocus.captive)
            {
                Keyboard keyboard = Keyboard.current;
                if (keyboard != null && keyboard.f2Key.wasPressedThisFrame)
                {
                    CyclePreset();
                    AnnouncePreset();
                }
            }
            FindCamera();
            Refresh();
        }

        void LateUpdate()
        {
            FindCamera();
            Refresh();
            RestScreen();
        }

        void RestScreen()
        {
            if (screenCamera == null) return;
            bool covered = display != null && display.isActiveAndEnabled && target != null && display.texture == target && sourceCamera != null && sourceCamera.isActiveAndEnabled && screenCamera.targetTexture == null;
            if (screenCamera.enabled == covered) screenCamera.enabled = !covered;
        }

        void OnBeginContext(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (screenCamera != null && !screenCamera.enabled) SupportedRenderingFeatures.active.rendersUIOverlay = false;
        }

        void OnDisable()
        {
            RenderPipelineManager.beginContextRendering -= OnBeginContext;
            ReleaseTarget();
            if (screenCamera != null) screenCamera.enabled = false;
        }

        void OnDestroy()
        {
            ReleaseTarget();
            if (Game.pixels == this) Game.pixels = null;
        }

        public Vector2 WorldToCanvas(Vector3 world, out bool visible)
        {
            Camera view = sourceCamera;
            if (view == null) view = LocalCamera();
            if (view == null)
            {
                visible = false;
                return Vector2.zero;
            }
            Vector3 point = view.WorldToScreenPoint(world);
            visible = point.z > 0f;
            if (view.targetTexture == null) return new Vector2(point.x / pixelScale, point.y / pixelScale);
            return new Vector2(point.x, point.y);
        }

        public void CyclePreset()
        {
            int count = presetHeights != null ? presetHeights.Length : 0;
            if (count == 0) return;
            int current = Mathf.Clamp(presetIndex, 0, count - 1);
            int scale = ScaleFor(presetHeights[current]);
            int next = current;
            for (int step = 1; step <= count; step++)
            {
                next = (current + step) % count;
                if (ScaleFor(presetHeights[next]) != scale) break;
            }
            SetPreset(next);
        }

        public void SetPreset(int index)
        {
            int count = presetHeights != null ? presetHeights.Length : 0;
            if (count == 0) return;
            presetIndex = Mathf.Clamp(index, 0, count - 1);
            GameSettings.pixelPreset = presetIndex;
            if (isActiveAndEnabled) Refresh();
        }

        void AnnouncePreset()
        {
            GameEvents.Notify("Pixels: " + presetLabel, UiTheme.info);
        }

        void FindCamera()
        {
            Camera desired = LocalCamera();
            if (desired == null || !desired.isActiveAndEnabled) desired = fallbackCamera;
            if (desired != sourceCamera) sourceCamera = desired;
        }

        static Camera LocalCamera()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || player.cameraRig == null) return null;
            return player.cameraRig.worldCamera;
        }

        int CurrentTargetHeight()
        {
            if (presetHeights == null || presetHeights.Length == 0) return 270;
            return Mathf.Max(0, presetHeights[Mathf.Clamp(presetIndex, 0, presetHeights.Length - 1)]);
        }

        void UpdateMetrics()
        {
            int screenWidth = Mathf.Max(1, Screen.width);
            int screenHeight = Mathf.Max(1, Screen.height);
            pixelScale = ScaleFor(CurrentTargetHeight());
            renderWidth = (screenWidth + pixelScale - 1) / pixelScale;
            renderHeight = (screenHeight + pixelScale - 1) / pixelScale;
        }

        static int ScaleFor(int height) => height > 0 ? Mathf.Max(1, Mathf.FloorToInt(Mathf.Max(1, Screen.height) / (float)height + 0.5f)) : 1;

        void Refresh()
        {
            UpdateMetrics();
            if (boundCamera != sourceCamera) Unbind();
            if (sourceCamera == null)
            {
                Unbind();
                SetDisplayVisible(false);
                Notify();
                return;
            }
            if (target == null || !target.IsCreated() || target.width != renderWidth || target.height != renderHeight) CreateTarget();
            if (boundCamera != sourceCamera || sourceCamera.targetTexture != target)
            {
                sourceCamera.targetTexture = target;
                boundCamera = sourceCamera;
            }
            UpdateDisplay();
            Notify();
        }

        void CreateTarget()
        {
            RenderTexture previous = target;
            var texture = new RenderTexture(renderWidth, renderHeight, 24, RenderTextureFormat.ARGB32);
            texture.name = "PixelTarget";
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.antiAliasing = 1;
            texture.useMipMap = false;
            texture.autoGenerateMips = false;
            texture.Create();
            target = texture;
            if (boundCamera != null && boundCamera.targetTexture == previous) boundCamera.targetTexture = target;
            if (display != null) display.texture = target;
            if (previous == null) return;
            previous.Release();
            Destroy(previous);
        }

        void UpdateDisplay()
        {
            if (display == null) return;
            if (display.texture != target) display.texture = target;
            float width = Mathf.Max(1, Screen.width) / (float)(renderWidth * pixelScale);
            float height = Mathf.Max(1, Screen.height) / (float)(renderHeight * pixelScale);
            display.uvRect = new Rect(0f, 0f, width, height);
            SetDisplayVisible(target != null);
        }

        void SetDisplayVisible(bool visible)
        {
            if (display != null && display.enabled != visible) display.enabled = visible;
        }

        void Unbind()
        {
            if (boundCamera != null && boundCamera.targetTexture == target) boundCamera.targetTexture = null;
            boundCamera = null;
        }

        void ReleaseTarget()
        {
            Unbind();
            SetDisplayVisible(false);
            if (display != null) display.texture = null;
            if (target == null) return;
            target.Release();
            Destroy(target);
            target = null;
        }

        void Notify()
        {
            if (notifiedScale == pixelScale && notifiedWidth == renderWidth && notifiedHeight == renderHeight) return;
            notifiedScale = pixelScale;
            notifiedWidth = renderWidth;
            notifiedHeight = renderHeight;
            changed?.Invoke();
        }
    }
}
