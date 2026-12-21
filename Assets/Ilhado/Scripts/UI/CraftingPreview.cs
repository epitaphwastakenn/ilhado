using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class CraftingPreview : MonoBehaviour
    {
        const int textureWidth = 976;
        const int textureHeight = 480;
        const float fieldOfView = 26f;
        const float spinSpeed = 26f;

        static readonly Vector3 origin = new Vector3(0f, -640f, 0f);

        readonly Light[] lights = new Light[3];
        Camera view;
        Transform pivot;
        Transform model;
        MeshFilter filter;
        MeshRenderer meshRenderer;
        RenderTexture texture;
        float yaw;

        public RenderTexture target => texture;

        public static CraftingPreview Create()
        {
            var go = new GameObject("CraftingPreviewRig");
            go.transform.position = origin;
            var preview = go.AddComponent<CraftingPreview>();
            preview.Setup();
            return preview;
        }

        void Setup()
        {
            pivot = new GameObject("Pivot").transform;
            pivot.SetParent(transform, false);
            var modelObject = new GameObject("Model");
            model = modelObject.transform;
            model.SetParent(pivot, false);
            filter = modelObject.AddComponent<MeshFilter>();
            meshRenderer = modelObject.AddComponent<MeshRenderer>();
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            var cameraObject = new GameObject("Camera");
            cameraObject.transform.SetParent(transform, false);
            view = cameraObject.AddComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(0f, 0f, 0f, 0f);
            view.fieldOfView = fieldOfView;
            view.nearClipPlane = 0.1f;
            view.farClipPlane = 30f;
            view.allowHDR = false;
            view.allowMSAA = false;
            view.cullingMask = ~((1 << Layers.ui) | Layers.viewModelMask);
            view.depth = -19f;
            view.enabled = false;
            var data = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            data.renderShadows = false;
            data.renderPostProcessing = false;
            lights[0] = AddLight(new Vector3(2.2f, 3f, -3.2f), new Color(1f, 0.95f, 0.88f, 1f), 6.5f);
            lights[1] = AddLight(new Vector3(-3f, 0.8f, -2.4f), new Color(0.65f, 0.76f, 1f, 1f), 4f);
            lights[2] = AddLight(new Vector3(0.4f, 2.6f, 3f), new Color(1f, 0.85f, 0.6f, 1f), 5f);
            SetVisible(false);
        }

        Light AddLight(Vector3 offset, Color color, float intensity)
        {
            var lightObject = new GameObject("Light");
            lightObject.transform.SetParent(transform, false);
            lightObject.transform.localPosition = offset;
            var added = lightObject.AddComponent<Light>();
            added.type = LightType.Point;
            added.color = color;
            added.intensity = intensity;
            added.range = 9f;
            added.shadows = LightShadows.None;
            added.renderMode = LightRenderMode.ForcePixel;
            return added;
        }

        public bool Show(ItemDefinition item)
        {
            Material material = CraftingGuide.MaterialOf(item);
            if (item == null || item.mesh == null || material == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Hide();
                return false;
            }
            if (texture == null)
            {
                texture = new RenderTexture(textureWidth, textureHeight, 24, RenderTextureFormat.ARGB32) { name = "CraftingPreview", filterMode = FilterMode.Bilinear };
                texture.Create();
            }
            if (filter.sharedMesh != item.mesh) yaw = -item.iconEuler.y;
            filter.sharedMesh = item.mesh;
            meshRenderer.sharedMaterial = material;
            Bounds bounds = item.mesh.bounds;
            float scale = 1f / Mathf.Max(0.001f, bounds.extents.magnitude);
            model.localScale = Vector3.one * scale;
            Vector3 extents = bounds.extents * scale;
            float wide = new Vector2(extents.x, extents.z).magnitude;
            float lean = item.weapon != null && extents.y > wide * 1.6f ? 58f : 0f;
            model.localRotation = Quaternion.Euler(0f, 0f, -lean);
            model.localPosition = model.localRotation * -bounds.center * scale;
            float cos = Mathf.Cos(lean * Mathf.Deg2Rad);
            float sin = Mathf.Sin(lean * Mathf.Deg2Rad);
            Frame(wide * cos + extents.y * sin, extents.y * cos + wide * sin, Mathf.Clamp(item.iconEuler.x, 10f, 38f));
            view.targetTexture = texture;
            view.enabled = true;
            SetVisible(true);
            return true;
        }

        void Frame(float wide, float high, float pitch)
        {
            float tilt = pitch * Mathf.Deg2Rad;
            float tall = high * Mathf.Cos(tilt) + wide * Mathf.Sin(tilt);
            float slope = Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad);
            float distance = Mathf.Max(tall / slope, wide / (slope * textureWidth / textureHeight)) * 1.12f + wide * 0.6f;
            Quaternion angle = Quaternion.Euler(pitch, 0f, 0f);
            view.transform.localRotation = angle;
            view.transform.localPosition = angle * Vector3.back * distance;
        }

        public void Hide()
        {
            if (view != null)
            {
                view.enabled = false;
                view.targetTexture = null;
            }
            SetVisible(false);
            if (texture == null) return;
            texture.Release();
            Destroy(texture);
            texture = null;
        }

        void SetVisible(bool visible)
        {
            if (pivot != null && pivot.gameObject.activeSelf != visible) pivot.gameObject.SetActive(visible);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null) lights[i].enabled = visible;
            }
        }

        void Update()
        {
            if (view == null || !view.enabled) return;
            yaw += spinSpeed * Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            pivot.localRotation = Quaternion.Euler(0f, yaw, 0f);
        }

        void OnDestroy()
        {
            Hide();
        }
    }
}
