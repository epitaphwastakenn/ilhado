using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class CombatScope : MonoBehaviour
    {
        public int sortingOrder = 5;
        public float punchPerDegree = 0.011f;
        public float maxPunch = 0.16f;
        public float punchDecay = 8f;
        public float openScale = 0.22f;
        public float lensRadius = 0.944f;
        public float swayPerDegree = 0.00016f;
        public float maxSway = 0.022f;
        public float swaySharpness = 11f;
        public float labelShowTime = 1.6f;

        const float margin = 4000f;

        static readonly Color ink = new Color(0.015f, 0.015f, 0.02f, 0.96f);
        static readonly Color halo = new Color(0.86f, 0.9f, 0.94f, 0.2f);
        static readonly Color glow = new Color(1f, 0.23f, 0.13f, 1f);

        static bool wheelUsed;

        Canvas canvas;
        CanvasGroup group;
        RectTransform root;
        RectTransform lens;
        RectTransform reticle;
        RectTransform zoomRoot;
        CanvasGroup zoomGroup;
        CanvasGroup hintGroup;
        TextMeshProUGUI zoomLabel;
        TextMeshProUGUI hint;
        bool hintPad;
        Image[] zoomTicks;
        WeaponController weapon;
        float blend = -1f;
        float punch;
        float builtHeight;
        float labelUntil;
        int shownZoom = -1;
        Vector2 sway;
        Vector2 lastLook;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => wheelUsed = false;

        public static CombatScope Create(Sprite sprite, WeaponController weapon)
        {
            var go = new GameObject("ScopeOverlay");
            var scope = go.AddComponent<CombatScope>();
            scope.weapon = weapon;
            scope.Build(sprite);
            return scope;
        }

        void Build(Sprite sprite)
        {
            canvas = UiKit.CreateCanvas("ScopeCanvas", sortingOrder, transform);
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
            group = canvas.gameObject.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;
            root = (RectTransform)canvas.transform;
            Image glass = UiKit.Icon(root, "Lens", sprite);
            lens = glass.rectTransform;
            Wall("Left", new Vector2(0f, 0.5f), new Vector2(1f, 0.5f));
            Wall("Right", new Vector2(1f, 0.5f), new Vector2(0f, 0.5f));
            Wall("Up", new Vector2(0.5f, 1f), new Vector2(0.5f, 0f));
            Wall("Down", new Vector2(0.5f, 0f), new Vector2(0.5f, 1f));
            SetBlend(0f);
        }

        void Wall(string side, Vector2 anchor, Vector2 pivot)
        {
            Image panel = UiKit.Panel(lens, side, Color.black, false);
            UiKit.Place(panel.rectTransform, anchor, pivot, Vector2.zero, new Vector2(margin, margin));
        }

        void Layout(float height)
        {
            builtHeight = height;
            shownZoom = -1;
            UiKit.Place(lens, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(height, height));
            if (reticle != null) Destroy(reticle.gameObject);
            if (zoomRoot != null) Destroy(zoomRoot.gameObject);
            reticle = UiKit.CreateRect("Reticle", root);
            UiKit.Place(reticle, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            reticle.SetAsFirstSibling();
            float unit = Mathf.Max(1f, Mathf.Round(height / 1080f));
            float radius = height * 0.5f * lensRadius;
            float post = Even(radius * 0.46f);
            float rim = Even(radius * 1.01f);
            float gap = Even(height * 0.0105f);
            for (int pass = 0; pass < 2; pass++)
            {
                float grow = pass == 0 ? unit : 0f;
                Color color = pass == 0 ? halo : ink;
                for (int side = 0; side < 4; side++)
                {
                    Arm(side, gap, post, 2f * unit, grow, color);
                    if (side > 0) Arm(side, post, rim, 6f * unit, grow, color);
                    for (int i = 1; i <= 4; i++) Tick(side, Even(gap + (post - gap) * i * 0.2f), (i % 2 == 0 ? 14f : 8f) * unit, 2f * unit, grow, color);
                }
            }
            Dot(8f * unit, ink);
            Dot(6f * unit, glow);
            BuildZoom(unit * Mathf.Max(1f, height / 1080f / unit), radius);
        }

        static float Even(float value) => Mathf.Round(value * 0.5f) * 2f;

        void Arm(int side, float from, float to, float thickness, float grow, Color color)
        {
            bool vertical = side < 2;
            float sign = side % 2 == 0 ? 1f : -1f;
            float middle = (from + to) * 0.5f * sign;
            var size = new Vector2(to - from + grow * 2f, thickness + grow * 2f);
            Bar(vertical ? new Vector2(0f, middle) : new Vector2(middle, 0f), vertical ? new Vector2(size.y, size.x) : size, color);
        }

        void Tick(int side, float distance, float length, float thickness, float grow, Color color)
        {
            bool vertical = side < 2;
            float along = distance * (side % 2 == 0 ? 1f : -1f);
            var size = new Vector2(length + grow * 2f, thickness + grow * 2f);
            Bar(vertical ? new Vector2(0f, along) : new Vector2(along, 0f), vertical ? size : new Vector2(size.y, size.x), color);
        }

        void Bar(Vector2 position, Vector2 size, Color color)
        {
            Image bar = UiKit.Panel(reticle, "Bar", color, false);
            UiKit.Place(bar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, size);
        }

        void Dot(float size, Color color)
        {
            Image dot = UiKit.Panel(reticle, "Dot", color, false);
            dot.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
        }

        void BuildZoom(float unit, float radius)
        {
            var place = new Vector2(Mathf.Round(radius * 0.52f), -Mathf.Round(radius * 0.6f));
            zoomRoot = UiKit.CreateRect("Zoom", root);
            UiKit.Place(zoomRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), place, new Vector2(220f * unit, 80f * unit));
            zoomGroup = zoomRoot.gameObject.AddComponent<CanvasGroup>();
            zoomLabel = UiCoreStyle.OutlinedText(zoomRoot, "Value", string.Empty, 30f * unit, Color.white, TextAlignmentOptions.Center);
            UiKit.Place(zoomLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(220f * unit, 38f * unit));
            float[] steps = WeaponController.zoomSteps;
            zoomTicks = new Image[steps.Length];
            float span = Mathf.Round(11f * unit);
            for (int i = 0; i < steps.Length; i++)
            {
                zoomTicks[i] = UiKit.Panel(zoomRoot, "Step", Color.white, false);
                float tall = Mathf.Approximately(steps[i], Mathf.Round(steps[i])) ? 11f : 7f;
                UiKit.Place(zoomTicks[i].rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0f), new Vector2((i - (steps.Length - 1) * 0.5f) * span, -Mathf.Round(53f * unit)), new Vector2(Mathf.Round(3f * unit), Mathf.Round(tall * unit)));
            }
            hint = UiCoreStyle.OutlinedText(zoomRoot, "Hint", ZoomKeys(), 17f * unit, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(hint.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -58f * unit), new Vector2(220f * unit, 24f * unit));
            hintGroup = hint.gameObject.AddComponent<CanvasGroup>();
            hintGroup.alpha = wheelUsed ? 0f : 1f;
        }

        string ZoomKeys()
        {
            hintPad = GameInput.usingPad;
            return hintPad ? GameInput.KeyName("<Gamepad>/leftShoulder") + " / " + GameInput.KeyName("<Gamepad>/rightShoulder") : "Roda do mouse";
        }

        public void ShowZoom()
        {
            wheelUsed = true;
            labelUntil = Time.time + labelShowTime;
        }

        public void Punch(float degrees)
        {
            punch = Mathf.Min(maxPunch, punch + degrees * punchPerDegree);
        }

        void LateUpdate()
        {
            if (lens == null || blend <= 0f) return;
            float dt = Time.deltaTime;
            float height = root.rect.height;
            if (height > 1f && Mathf.Abs(height - builtHeight) > 0.5f) Layout(height);
            punch *= Mathf.Exp(-punchDecay * dt);
            if (punch < 0.001f) punch = 0f;
            UpdateSway(dt);
            float scale = 1f + punch + openScale * (1f - blend);
            lens.localScale = new Vector3(scale, scale, 1f);
            lens.anchoredPosition = sway * builtHeight;
            UpdateZoom(dt);
        }

        void UpdateSway(float dt)
        {
            PlayerMotor motor = weapon != null && weapon.owner != null ? weapon.owner.motor : null;
            if (motor == null || dt <= 0f) return;
            var look = new Vector2(motor.yaw, motor.pitch);
            var speed = new Vector2(Mathf.DeltaAngle(lastLook.x, look.x), Mathf.DeltaAngle(lastLook.y, look.y)) / dt;
            lastLook = look;
            Vector2 target = Vector2.ClampMagnitude(new Vector2(-speed.x, speed.y) * (swayPerDegree * weapon.scopeZoom), maxSway);
            sway = Vector2.Lerp(sway, target, 1f - Mathf.Exp(-swaySharpness * dt));
        }

        void UpdateZoom(float dt)
        {
            if (weapon == null || zoomLabel == null) return;
            int index = weapon.zoomIndex;
            if (index != shownZoom)
            {
                shownZoom = index;
                zoomLabel.text = InventoryUi.Number(WeaponController.zoomSteps[index]) + "x";
                for (int i = 0; i < zoomTicks.Length; i++) zoomTicks[i].color = i == index ? UiTheme.accent : new Color(1f, 1f, 1f, i < index ? 0.75f : 0.3f);
            }
            if (hintPad != GameInput.usingPad) hint.text = ZoomKeys();
            float fade = 1f - Mathf.Exp(-9f * dt);
            zoomGroup.alpha = Mathf.Lerp(zoomGroup.alpha, Time.time < labelUntil || !wheelUsed ? 1f : 0.6f, fade);
            hintGroup.alpha = Mathf.Lerp(hintGroup.alpha, wheelUsed ? 0f : 1f, fade);
        }

        public void SetBlend(float value)
        {
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(value, blend) || group == null || canvas == null) return;
            if (value > 0f && blend <= 0f) Settle();
            blend = value;
            group.alpha = value;
            bool visible = value > 0.001f;
            if (canvas.enabled != visible) canvas.enabled = visible;
        }

        void Settle()
        {
            sway = Vector2.zero;
            punch = 0f;
            PlayerMotor motor = weapon != null && weapon.owner != null ? weapon.owner.motor : null;
            if (motor != null) lastLook = new Vector2(motor.yaw, motor.pitch);
        }
    }
}
