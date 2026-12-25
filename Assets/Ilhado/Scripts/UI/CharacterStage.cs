using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public sealed class CharacterStage : MonoBehaviour
    {
        const float sharpenDelay = 0.45f;
        const float nearestSpan = 0.42f;
        const float widestSpan = 2.5f;
        const float narrowest = 0.72f;

        public Vector3 origin = new Vector3(0f, -600f, 0f);

        readonly Light[] lights = new Light[3];
        GameObject body;
        CharacterModel character;
        Camera lens;
        RenderTexture texture;
        PortraitFrame current;
        PortraitFrame goal;
        float fit = 1f;
        float idleTime;
        float quietTime;
        bool sharp;
        bool shown;

        public RenderTexture target => texture;
        public CharacterModel model => character;
        public Vector2 feetPoint { get; private set; }
        public float feetScale { get; private set; }
        public bool isSettled => character != null && character.lookReady && !character.lookBusy;

        public static CharacterStage Create(GameObject prefab)
        {
            if (prefab == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return null;
            var go = new GameObject("CharacterStage");
            var stage = go.AddComponent<CharacterStage>();
            stage.Setup(prefab);
            return stage;
        }

        void Setup(GameObject prefab)
        {
            transform.position = origin;
            body = Instantiate(prefab, origin, Quaternion.identity, transform);
            body.name = "StageModel";
            character = body.GetComponentInChildren<CharacterModel>(true);
            character.rushLook = true;
            character.closeUp = true;
            lens = PortraitRig.AddCamera(transform, -20f);
            PortraitRig.AddLights(transform, lights);
            current = goal = new PortraitFrame(20f, 4f, 0f, 0.98f, 2.3f);
            Hide();
        }

        public void Show(int width, int height)
        {
            width = Mathf.Clamp(width, 64, 2048);
            height = Mathf.Clamp(height, 64, 2048);
            if (texture == null || texture.width != width || texture.height != height)
            {
                Release();
                texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { name = "CharacterStage", filterMode = FilterMode.Bilinear };
                texture.Create();
            }
            lens.targetTexture = texture;
            lens.aspect = width / (float)height;
            fit = Mathf.Max(1f, narrowest / lens.aspect);
            lens.enabled = true;
            body.SetActive(true);
            SetLights(true);
            shown = true;
            current = goal;
            Place();
        }

        public void Hide()
        {
            shown = false;
            if (lens != null)
            {
                lens.enabled = false;
                lens.targetTexture = null;
            }
            if (body != null) body.SetActive(false);
            SetLights(false);
            Release();
        }

        void SetLights(bool on)
        {
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null) lights[i].enabled = on;
            }
        }

        public void Focus(PortraitFrame frame)
        {
            goal = frame;
        }

        public void Snap()
        {
            current = goal;
            Place();
        }

        public void Turn(float degrees)
        {
            goal.yaw += degrees;
        }

        public void Drag(Vector2 delta)
        {
            goal.yaw -= delta.x * 0.45f;
            current.yaw -= delta.x * 0.3f;
            goal.height = Mathf.Clamp(goal.height - delta.y * 0.0011f * goal.span, 0.1f, 1.75f);
        }

        public void Zoom(float steps)
        {
            float before = goal.span;
            goal.span = Mathf.Clamp(goal.span * Mathf.Pow(0.86f, steps), nearestSpan, widestSpan);
            float change = Mathf.InverseLerp(widestSpan, nearestSpan, goal.span) - Mathf.InverseLerp(widestSpan, nearestSpan, before);
            float pull = Mathf.Clamp01(Mathf.Abs(change) * 1.6f);
            goal.height = Mathf.Lerp(goal.height, change > 0f ? 1.58f : 0.95f, pull);
            goal.side = Mathf.Lerp(goal.side, 0f, pull);
            goal.depth = Mathf.Lerp(goal.depth, 0f, pull);
        }

        public void Apply(CharacterProfile profile)
        {
            if (character == null) return;
            bool posed = character.profile[Trait.Pose] != profile[Trait.Pose];
            if (!character.profile.Equals(profile))
            {
                character.ApplyProfile(profile);
                Soften();
            }
            if (posed) character.ShowIdle();
        }

        public void Wear(string[] outfit)
        {
            if (character == null) return;
            Dress(character, outfit);
            Soften();
        }

        public static void Dress(CharacterModel target, string[] outfit)
        {
            for (EquipSlot slot = EquipSlot.Hat; slot <= EquipSlot.Relic; slot++)
            {
                ItemDefinition worn = null;
                for (int i = 0; outfit != null && Game.items != null && i < outfit.Length; i++)
                {
                    ItemDefinition item = Game.items.Find(outfit[i]);
                    if (item != null && item.isClothing && ItemRules.SlotFor(item.clothingSlot) == slot) worn = item;
                }
                target.SetClothing(slot, worn);
            }
        }

        void Soften()
        {
            quietTime = 0f;
            if (sharp) character.SharpenLook(CharacterTailor.playerWidth);
            sharp = false;
        }

        void Update()
        {
            if (!shown) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            current = PortraitFrame.Lerp(current, goal, 1f - Mathf.Exp(-9f * dt));
            quietTime += dt;
            if (!sharp && quietTime > sharpenDelay && isSettled)
            {
                sharp = true;
                character.SharpenLook(CharacterTailor.portraitWidth);
            }
            Place();
        }

        void Place()
        {
            body.transform.rotation = Quaternion.Euler(0f, current.yaw, 0f);
            PortraitFrame seen = current;
            seen.span *= fit;
            PortraitRig.Aim(lens.transform, origin, seen);
            Vector3 feet = lens.WorldToViewportPoint(origin);
            feetPoint = new Vector2(feet.x, feet.y);
            feetScale = 1f / Mathf.Max(0.05f, seen.span);
        }

        void Release()
        {
            if (lens != null) lens.targetTexture = null;
            if (texture == null) return;
            texture.Release();
            Destroy(texture);
            texture = null;
        }

        void OnDestroy()
        {
            Release();
        }
    }
}
