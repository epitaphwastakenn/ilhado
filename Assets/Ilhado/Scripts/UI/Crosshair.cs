using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class Crosshair : MonoBehaviour, IHudElement
    {
        public float armLength = 12f;
        public float armThickness = 2f;
        public float minGap = 5f;
        public float maxGap = 140f;
        public float sharpness = 22f;
        public float hitTime = 0.22f;
        public float killTime = 0.45f;

        static readonly Color shadow = new Color(0f, 0f, 0f, 0.55f);
        static readonly Color criticalColor = new Color(1f, 0.86f, 0.25f, 1f);
        static readonly Color immuneColor = new Color(0.62f, 0.66f, 0.74f, 0.85f);

        Hud hud;
        RectTransform center;
        RectTransform up;
        RectTransform down;
        RectTransform left;
        RectTransform right;
        CanvasGroup armsGroup;
        CanvasGroup dotGroup;
        RectTransform hitRoot;
        CanvasGroup hitGroup;
        Image[] hitLines;
        float gap;
        float appliedGap = -1f;
        float hitTimer;
        float hitLength;
        float hitScale = 1f;
        bool shown = true;

        public void Build(Hud owner)
        {
            hud = owner;
            center = UiKit.CreateRect("Center", transform);
            UiKit.Place(center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            RectTransform dotRoot = UiKit.CreateRect("Dot", center);
            UiKit.Place(dotRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(8f, 8f));
            dotGroup = dotRoot.gameObject.AddComponent<CanvasGroup>();
            Image dotShadow = UiKit.Panel(dotRoot, "Shadow", shadow, false);
            dotShadow.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(dotShadow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(7f, 7f));
            Image dot = UiKit.Panel(dotRoot, "Fill", Color.white, false);
            dot.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4f, 4f));
            RectTransform arms = UiKit.CreateRect("Arms", center);
            UiKit.Place(arms, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            armsGroup = arms.gameObject.AddComponent<CanvasGroup>();
            up = Arm(arms, "Up", new Vector2(0.5f, 0f), true);
            down = Arm(arms, "Down", new Vector2(0.5f, 1f), true);
            left = Arm(arms, "Left", new Vector2(1f, 0.5f), false);
            right = Arm(arms, "Right", new Vector2(0f, 0.5f), false);
            hitRoot = UiKit.CreateRect("Hitmarker", center);
            UiKit.Place(hitRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            hitGroup = hitRoot.gameObject.AddComponent<CanvasGroup>();
            hitGroup.alpha = 0f;
            hitLines = new Image[4];
            for (int i = 0; i < 4; i++)
            {
                float angle = 45f + i * 90f;
                RectTransform pivot = UiKit.CreateRect("Line" + i, hitRoot);
                UiKit.Place(pivot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                pivot.localRotation = Quaternion.Euler(0f, 0f, -angle);
                Image back = UiKit.Panel(pivot, "Shadow", shadow, false);
                UiKit.Place(back.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(0f, 7f), new Vector2(armThickness + 2f, 12f));
                hitLines[i] = UiKit.Panel(pivot, "Fill", Color.white, false);
                UiKit.Place(hitLines[i].rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(armThickness, 10f));
            }
            gap = minGap;
            PlaceArms(minGap);
            BuildPips();
            GameEvents.hitConfirmed += OnHitConfirmed;
        }

        void OnDestroy()
        {
            GameEvents.hitConfirmed -= OnHitConfirmed;
        }

        RectTransform Arm(RectTransform parent, string name, Vector2 pivot, bool vertical)
        {
            RectTransform arm = UiKit.CreateRect(name, parent);
            Vector2 size = vertical ? new Vector2(armThickness, armLength) : new Vector2(armLength, armThickness);
            UiKit.Place(arm, new Vector2(0.5f, 0.5f), pivot, Vector2.zero, size);
            Image back = UiKit.Panel(arm, "Shadow", shadow, false);
            UiKit.Stretch(back.rectTransform, -1f, -1f, -1f, -1f);
            Image fill = UiKit.Panel(arm, "Fill", Color.white, false);
            UiKit.Stretch(fill.rectTransform);
            return arm;
        }

        public void Clear()
        {
            hitTimer = 0f;
            if (hitGroup != null) hitGroup.alpha = 0f;
        }

        void OnHitConfirmed(HitConfirm hit)
        {
            if (hit.amount <= 0f && !hit.killed)
            {
                if (hitTimer > 0f) return;
                for (int i = 0; i < hitLines.Length; i++) hitLines[i].color = immuneColor;
                hitLength = hitTime * 0.7f;
                hitTimer = hitLength;
                hitScale = 1.05f;
                return;
            }
            Color color = hit.killed ? UiTheme.bad : hit.critical ? criticalColor : hit.structure ? UiTheme.info : Color.white;
            for (int i = 0; i < hitLines.Length; i++) hitLines[i].color = color;
            hitLength = hit.killed ? killTime : hitTime;
            hitTimer = hitLength;
            hitScale = hit.killed ? 1.9f : hit.critical ? 1.6f : 1.4f;
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            PlayerAgent player = Game.localPlayer;
            bool visible = hud != null && hud.showGameplay && player != null && player.isAlive && !(player.seat != null && player.seat.isDriver && (player.seat.vehicle.armament == null || !player.seat.vehicle.armament.Mans(0)));
            SetShown(visible);
            UpdateHitmarker(dt, visible);
            if (!visible) return;
            WeaponController weapon = player.weapon;
            WeaponDefinition definition = weapon != null ? weapon.heldWeapon : null;
            bool gun = definition != null && definition.isGun;
            bool thirdPerson = player.cameraRig != null && player.cameraRig.isThirdPerson;
            bool building = player.buildTool != null && player.buildTool.isActive;
            ShowPips(weapon, building ? null : definition, dt);
            float aim = gun && !thirdPerson && !definition.isEnergy && !definition.isMagic && definition.action != WeaponAction.Beam ? Mathf.Clamp01(weapon.aimBlend) : 0f;
            float armsAlpha = gun && !building && definition.magic != MagicKind.Fall ? 1f - aim : 0f;
            if (!Mathf.Approximately(armsGroup.alpha, armsAlpha)) armsGroup.alpha = armsAlpha;
            float dotAlpha = 1f - aim;
            if (!Mathf.Approximately(dotGroup.alpha, dotAlpha)) dotGroup.alpha = dotAlpha;
            if (!gun) return;
            float target = minGap + SpreadToPixels(weapon.currentSpread, player);
            target = Mathf.Clamp(target, minGap, maxGap);
            gap = Mathf.Lerp(gap, target, 1f - Mathf.Exp(-sharpness * dt));
            if (Mathf.Abs(gap - appliedGap) > 0.1f) PlaceArms(gap);
        }

        float SpreadToPixels(float spread, PlayerAgent player)
        {
            Camera camera = player.cameraRig != null ? player.cameraRig.worldCamera : null;
            float fov = camera != null ? camera.fieldOfView : GameSettings.fieldOfView;
            float halfHeight = ((RectTransform)transform).rect.height * 0.5f;
            float tanHalf = Mathf.Tan(Mathf.Clamp(fov, 5f, 170f) * 0.5f * Mathf.Deg2Rad);
            return Mathf.Tan(Mathf.Clamp(spread, 0f, 45f) * Mathf.Deg2Rad) / tanHalf * halfHeight;
        }

        void PlaceArms(float value)
        {
            appliedGap = value;
            up.anchoredPosition = new Vector2(0f, value);
            down.anchoredPosition = new Vector2(0f, -value);
            left.anchoredPosition = new Vector2(-value, 0f);
            right.anchoredPosition = new Vector2(value, 0f);
        }

        void SetShown(bool visible)
        {
            if (shown == visible) return;
            shown = visible;
            center.gameObject.SetActive(visible);
        }

        void UpdateHitmarker(float dt, bool visible)
        {
            if (hitTimer <= 0f) return;
            hitTimer -= dt;
            if (!visible || hitTimer <= 0f)
            {
                hitTimer = 0f;
                hitGroup.alpha = 0f;
                return;
            }
            float t = 1f - hitTimer / Mathf.Max(0.01f, hitLength);
            float pop = Mathf.Lerp(hitScale, 1f, Mathf.Clamp01(t * 4f));
            hitRoot.localScale = new Vector3(pop, pop, 1f);
            hitGroup.alpha = Mathf.Clamp01(hitTimer / Mathf.Max(0.01f, hitLength) * 1.8f);
        }
    }
}
