using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class AttachmentPreview : MonoBehaviour
    {
        const float fieldOfView = 22f;
        const float restYaw = -90f;
        const float restPitch = 9f;
        const float dragSpeed = 0.32f;

        static readonly Vector3 origin = new Vector3(0f, -700f, 0f);

        readonly Light[] lights = new Light[3];
        Camera view;
        Transform pivot;
        Transform model;
        MeshFilter filter;
        MeshRenderer meshRenderer;
        RenderTexture texture;
        Vector2 turn;
        Vector2 shownTurn;
        float untouched;
        float wantedDistance = 5f;
        float distance = 5f;
        float pop;
        ItemDefinition shownItem;

        public RenderTexture target => texture;

        public static AttachmentPreview Create()
        {
            var go = new GameObject("BancadaDeArmas");
            go.transform.position = origin;
            var preview = go.AddComponent<AttachmentPreview>();
            preview.Setup();
            return preview;
        }

        void Setup()
        {
            pivot = new GameObject("Pivo").transform;
            pivot.SetParent(transform, false);
            model = new GameObject("Arma").transform;
            model.SetParent(pivot, false);
            filter = model.gameObject.AddComponent<MeshFilter>();
            meshRenderer = model.gameObject.AddComponent<MeshRenderer>();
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
            view.cullingMask = ~((1 << Layers.ui) | Layers.viewModelMask);
            view.depth = -18f;
            view.enabled = false;
            var data = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            data.renderShadows = false;
            data.renderPostProcessing = false;
            lights[0] = AddLight(new Vector3(1.8f, 3f, -3.4f), new Color(1f, 0.95f, 0.88f, 1f), 8f);
            lights[1] = AddLight(new Vector3(-3.2f, 0.6f, -2.6f), new Color(0.65f, 0.76f, 1f, 1f), 5f);
            lights[2] = AddLight(new Vector3(0.4f, 2.6f, 3f), new Color(1f, 0.85f, 0.6f, 1f), 6f);
            SetVisible(false);
        }

        Light AddLight(Vector3 offset, Color color, float intensity)
        {
            var added = new GameObject("Luz").AddComponent<Light>();
            added.transform.SetParent(transform, false);
            added.transform.localPosition = offset;
            added.type = LightType.Point;
            added.color = color;
            added.intensity = intensity;
            added.range = 9f;
            added.shadows = LightShadows.None;
            added.renderMode = LightRenderMode.ForcePixel;
            return added;
        }

        public bool Show(ItemDefinition item, uint extra, Vector2Int size)
        {
            Mesh mesh = WeaponFit.WholeMesh(item, extra);
            Material material = CraftingGuide.MaterialOf(item);
            if (mesh == null || material == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Hide();
                return false;
            }
            if (texture == null || texture.width != size.x || texture.height != size.y)
            {
                Release();
                texture = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32) { name = "BancadaDeArmas", filterMode = FilterMode.Bilinear, antiAliasing = 4 };
                texture.Create();
            }
            if (item != shownItem)
            {
                turn = Vector2.zero;
                shownTurn = new Vector2(36f, 0f);
                untouched = 0f;
            }
            else if (filter.sharedMesh != mesh) pop = 1f;
            shownItem = item;
            filter.sharedMesh = mesh;
            meshRenderer.sharedMaterial = material;
            Bounds bounds = item.mesh.bounds;
            float scale = 1f / Mathf.Max(0.001f, bounds.extents.z);
            model.localScale = Vector3.one * scale;
            model.localPosition = -bounds.center * scale;
            float slope = Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad);
            float aspect = size.x / (float)size.y;
            float tall = Mathf.Max(bounds.extents.y * scale, 0.32f);
            float reach = Mathf.Max(Mathf.Abs(mesh.bounds.max.z - bounds.center.z), Mathf.Abs(mesh.bounds.min.z - bounds.center.z)) * scale;
            wantedDistance = Mathf.Max((reach * 1.12f + 0.12f) / (slope * aspect), tall * 1.6f / slope);
            if (untouched == 0f && pop == 0f) distance = wantedDistance;
            view.transform.localRotation = Quaternion.identity;
            view.targetTexture = texture;
            view.enabled = true;
            SetVisible(true);
            Pose();
            return true;
        }

        public void Drag(Vector2 delta)
        {
            turn.x -= delta.x * dragSpeed;
            turn.y = Mathf.Clamp(turn.y - delta.y * dragSpeed, -60f, 60f);
            untouched = 0f;
        }

        public void Hide()
        {
            if (view != null)
            {
                view.enabled = false;
                view.targetTexture = null;
            }
            SetVisible(false);
            shownItem = null;
            Release();
        }

        void Release()
        {
            if (texture == null) return;
            if (view != null) view.targetTexture = null;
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
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            untouched += dt;
            pop = Mathf.MoveTowards(pop, 0f, dt * 5f);
            shownTurn = Vector2.Lerp(shownTurn, turn, 1f - Mathf.Exp(-9f * dt));
            distance = Mathf.Lerp(distance, wantedDistance, 1f - Mathf.Exp(-6f * dt));
            Pose();
        }

        void Pose()
        {
            float idle = Mathf.Clamp01(untouched - 0.6f);
            float sway = Mathf.Sin(Time.unscaledTime * 0.7f) * 9f * idle;
            pivot.localRotation = Quaternion.Euler(-(restPitch + shownTurn.y), 0f, 0f) * Quaternion.Euler(0f, restYaw + shownTurn.x + sway, 0f);
            view.transform.localPosition = Vector3.back * distance;
            pivot.localScale = Vector3.one * (1f + 0.045f * Mathf.Sin(pop * Mathf.PI));
        }

        void OnDestroy() => Hide();
    }
}
