using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class HudHook : MonoBehaviour
    {
        static HudHook instance;

        VehicleHeliCarga heli;
        RectTransform mark;
        CanvasGroup group;
        Image frame;
        TextMeshProUGUI label;
        Vehicle shown;
        bool shownHeld;
        int shownBindings = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public static void Show(VehicleHeliCarga next)
        {
            if (Game.ui == null || Game.ui.hud == null || Game.ui.hud.headless) return;
            if (instance == null)
            {
                RectTransform rect = UiKit.CreateRect("Gancho", Game.ui.hud.transform);
                UiKit.Stretch(rect);
                rect.gameObject.AddComponent<Canvas>();
                instance = rect.gameObject.AddComponent<HudHook>();
                instance.Build();
            }
            instance.heli = next;
            instance.shown = null;
        }

        void Build()
        {
            var middle = new Vector2(0.5f, 0.5f);
            mark = UiKit.CreateRect("Alvo", transform);
            UiKit.Place(mark, middle, middle, Vector2.zero, new Vector2(84f, 84f));
            group = mark.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            frame = UiKit.Panel(mark, "Moldura", UiTheme.good, false);
            frame.sprite = MapIcons.frameSprite;
            UiKit.Stretch(frame.rectTransform);
            label = UiCoreStyle.Line(UiCoreStyle.OutlinedText(mark, "Texto", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            label.fontStyle = FontStyles.Bold;
            UiKit.Place(label.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(640f, 28f));
        }

        void LateUpdate()
        {
            bool works = heli != null && heli.IsSpawned && heli.worksWinch && Game.ui != null && Game.ui.hud != null && Game.ui.hud.showGameplay;
            Vehicle held = works ? heli.cargo : null;
            Vehicle target = held != null ? held : works ? heli.target : null;
            Vector2 at = Vector2.zero;
            bool seen = target != null && HudProjection.WorldToLocal(HudProjection.LocalCamera(), (RectTransform)transform, target.center, out at);
            float goal = seen ? held != null ? 0.55f : 1f : 0f;
            group.alpha = Mathf.MoveTowards(group.alpha, goal, Time.unscaledDeltaTime * 6f);
            if (!seen) return;
            at.y = Mathf.Max(at.y, -((RectTransform)transform).rect.height * 0.5f + 190f);
            mark.anchoredPosition = at;
            if (target == shown && shownHeld == (held != null) && shownBindings == GameInput.bindingsVersion) return;
            shown = target;
            shownHeld = held != null;
            shownBindings = GameInput.bindingsVersion;
            frame.color = shownHeld ? UiTheme.accent : UiTheme.good;
            label.text = "<b>" + UiKit.Colored("[" + GameInput.FireLabel() + "]", UiTheme.accent) + "</b> " + (shownHeld ? "soltar " : "fisgar ") + target.displayName;
        }
    }
}
