using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class MenuPreview : MonoBehaviour
    {
        public Vector3 origin = new Vector3(0f, -500f, 0f);
        public int textureWidth = 560;
        public int textureHeight = 760;
        public float cameraDistance = 4.5f;
        public float cameraHeight = 1.2f;
        public float lookHeight = 0.96f;
        public float fieldOfView = 30f;
        public float idleSpinSpeed = 14f;
        public float dragSensitivity = 0.45f;
        public float idleDelay = 2.5f;

        readonly Light[] lights = new Light[3];
        Camera previewCamera;
        GameObject modelObject;
        CharacterModel character;
        RenderTexture texture;
        float yaw = -26f;
        float spin;
        float idleTimer;

        public RenderTexture target => texture;
        public CharacterModel model => character;
        public bool hasModel => character != null;

        public static MenuPreview Create(GameObject prefab, Transform parent, bool inventory = false)
        {
            var go = new GameObject("CharacterPreviewRig");
            if (parent != null) go.transform.SetParent(parent, false);
            var preview = go.AddComponent<MenuPreview>();
            if (inventory)
            {
                preview.textureWidth = 360;
                preview.textureHeight = 720;
                preview.cameraDistance = 4.85f;
                preview.cameraHeight = 1.15f;
                preview.lookHeight = 1.07f;
                preview.origin.y = -550f;
                preview.yaw = 20f;
                preview.idleSpinSpeed = 0f;
            }
            preview.Setup(prefab);
            return preview;
        }

        void Setup(GameObject prefab)
        {
            transform.SetPositionAndRotation(origin, Quaternion.identity);
            if (prefab != null)
            {
                modelObject = Instantiate(prefab, origin, Quaternion.Euler(0f, yaw, 0f), transform);
                modelObject.name = "PreviewModel";
                character = modelObject.GetComponentInChildren<CharacterModel>(true);
                if (character != null) character.rushLook = character.closeUp = true;
            }
            var cameraObject = new GameObject("PreviewCamera");
            cameraObject.transform.SetParent(transform, false);
            Vector3 eye = origin + new Vector3(0f, cameraHeight, cameraDistance);
            cameraObject.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(origin + new Vector3(0f, lookHeight, 0f) - eye, Vector3.up));
            previewCamera = cameraObject.AddComponent<Camera>();
            previewCamera.enabled = false;
            previewCamera.clearFlags = CameraClearFlags.SolidColor;
            previewCamera.backgroundColor = new Color(0.07f, 0.08f, 0.09f, 0f);
            previewCamera.fieldOfView = fieldOfView;
            previewCamera.nearClipPlane = 0.1f;
            previewCamera.farClipPlane = 14f;
            previewCamera.allowHDR = false;
            previewCamera.allowMSAA = false;
            previewCamera.cullingMask = ~((1 << Layers.ui) | Layers.viewModelMask);
            previewCamera.depth = -20f;
            lights[0] = AddLight("KeyLight", new Vector3(1.7f, 2.4f, 2.6f), new Color(1f, 0.95f, 0.88f, 1f), 13f);
            lights[1] = AddLight("FillLight", new Vector3(-2.2f, 1.2f, 1.6f), new Color(0.65f, 0.75f, 1f, 1f), 6f);
            lights[2] = AddLight("RimLight", new Vector3(0f, 2.2f, -2.2f), new Color(1f, 0.85f, 0.6f, 1f), 7f);
            if (idleSpinSpeed == 0) foreach (var light in lights) light.intensity *= .55f;
            SetModelVisible(false);
        }

        Light AddLight(string lightName, Vector3 offset, Color color, float intensity)
        {
            var lightObject = new GameObject(lightName);
            lightObject.transform.SetParent(transform, false);
            lightObject.transform.position = origin + offset;
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = 9f;
            light.shadows = LightShadows.None;
            light.renderMode = LightRenderMode.ForcePixel;
            light.enabled = false;
            return light;
        }

        public void Activate()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            if (texture == null)
            {
                texture = new RenderTexture(textureWidth, textureHeight, 24, RenderTextureFormat.ARGB32);
                texture.name = "CharacterPreview";
                texture.antiAliasing = 1;
                texture.filterMode = FilterMode.Bilinear;
                texture.Create();
            }
            previewCamera.targetTexture = texture;
            previewCamera.enabled = true;
            idleTimer = 0f;
            SetModelVisible(true);
        }

        public void Deactivate()
        {
            if (previewCamera != null)
            {
                previewCamera.enabled = false;
                previewCamera.targetTexture = null;
            }
            SetModelVisible(false);
            ReleaseTexture();
        }

        public void Drag(float deltaX)
        {
            yaw -= deltaX * dragSensitivity;
            spin = 0f;
            idleTimer = idleDelay;
        }

        public void Apply(CharacterProfile profile)
        {
            if (character == null) return;
            character.ApplyProfile(profile);
        }

        public void Dress(EquipSlot slot, string itemId)
        {
            if (character == null) return;
            ItemDefinition item = Game.items != null && !string.IsNullOrEmpty(itemId) ? Game.items.Find(itemId) : null;
            character.SetClothing(slot, item);
        }

        void SetModelVisible(bool visible)
        {
            if (modelObject != null && modelObject.activeSelf != visible) modelObject.SetActive(visible);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null) lights[i].enabled = visible;
            }
        }

        void Update()
        {
            if (previewCamera == null || !previewCamera.enabled) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (idleTimer > 0f) idleTimer -= dt;
            else spin = Mathf.MoveTowards(spin, idleSpinSpeed, dt * 20f);
            yaw += spin * dt;
            if (modelObject != null) modelObject.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        void ReleaseTexture()
        {
            if (texture == null) return;
            texture.Release();
            Destroy(texture);
            texture = null;
        }

        void OnDestroy()
        {
            if (previewCamera != null) previewCamera.targetTexture = null;
            ReleaseTexture();
        }
    }
}
