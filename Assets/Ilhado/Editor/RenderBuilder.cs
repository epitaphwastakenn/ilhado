using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Ilhado.EditorTools
{
    public static class RenderBuilder
    {
        const int uiLayer = 5;

        public static void Run()
        {
            GameObject root = BuildKit.NewObject("PixelDisplay");
            var pixels = root.AddComponent<PixelRenderer>();
            pixels.screenCamera = CreateScreenCamera(root.transform);
            pixels.display = CreateDisplay(root.transform);
            pixels.sourceCamera = null;
            BuildKit.SavePrefab(root, AssetPaths.pixelDisplayPrefab);
        }

        static Camera CreateScreenCamera(Transform parent)
        {
            GameObject cameraObject = BuildKit.NewObject("ScreenCamera", parent);
            var screenCamera = cameraObject.AddComponent<Camera>();
            screenCamera.clearFlags = CameraClearFlags.SolidColor;
            screenCamera.backgroundColor = Color.black;
            screenCamera.cullingMask = 0;
            screenCamera.depth = 100f;
            screenCamera.allowHDR = false;
            screenCamera.allowMSAA = false;
            screenCamera.enabled = false;
            UniversalAdditionalCameraData data = screenCamera.GetUniversalAdditionalCameraData();
            data.renderType = CameraRenderType.Base;
            data.renderPostProcessing = false;
            data.antialiasing = AntialiasingMode.None;
            data.renderShadows = false;
            data.requiresDepthOption = CameraOverrideOption.Off;
            data.requiresColorOption = CameraOverrideOption.Off;
            return screenCamera;
        }

        static RawImage CreateDisplay(Transform parent)
        {
            GameObject canvasObject = BuildKit.NewObject("DisplayCanvas", parent, uiLayer);
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -100;
            canvas.pixelPerfect = false;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
            GameObject displayObject = BuildKit.NewObject("Display", canvasObject.transform, uiLayer);
            var rect = displayObject.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = displayObject.AddComponent<RawImage>();
            image.texture = null;
            image.uvRect = new Rect(0f, 0f, 1f, 1f);
            image.color = Color.white;
            image.raycastTarget = false;
            image.enabled = false;
            return image;
        }
    }
}
