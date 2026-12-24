using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class HudParachute : MonoBehaviour, IHudElement, IHudLayer
    {
        const float height = 42f;
        const float hintSeconds = 9f;

        static string promptText;
        static int promptBindings = -1;

        readonly List<string> pairs = new List<string>();
        Hud hud;
        RectTransform panel;
        UiHints keys;
        UiCoreTween tween;
        HudSlot slot;
        bool shown;
        float seen;
        int bindings = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            promptText = null;
            promptBindings = -1;
        }

        public static string Prompt(PlayerAgent player)
        {
            if (player == null || player.motor == null || !player.motor.canOpenCanopy) return null;
            if (promptText == null || promptBindings != GameInput.bindingsVersion)
            {
                promptBindings = GameInput.bindingsVersion;
                promptText = "[" + GameInput.KeyLabel(GameButton.Jump) + "] Abrir paraquedas";
            }
            return promptText;
        }

        public bool isEmpty => !panel.gameObject.activeSelf;

        public void Build(Hud owner)
        {
            hud = owner;
            Image strip = UiKit.Panel(transform, "GlideHints", UiTheme.panel, false);
            panel = strip.rectTransform;
            UiKit.Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(520f, height));
            UiKit.Outline(panel, UiTheme.border, 1f);
            keys = UiHints.Create(panel);
            keys.rectTransform.anchoredPosition = new Vector2(0f, 8f);
            tween = UiCoreTween.Attach(panel, 0.18f);
            tween.Hide();
            slot = hud.stack.Add(HudZone.Hotbar, panel, 6, UiTheme.gapSmall, tween);
        }

        void Update()
        {
            PlayerAgent player = Game.localPlayer;
            bool gliding = hud != null && hud.showGameplay && player != null && player.isAlive && player.motor != null && player.motor.isGliding;
            seen = gliding ? seen + Time.unscaledDeltaTime : 0f;
            bool show = gliding && seen > 0.9f && seen < hintSeconds;
            slot.Show(shown, height);
            if (show && bindings != GameInput.bindingsVersion) Write();
            if (show == shown) return;
            shown = show;
            if (show) tween.In(new Vector2(0f, -8f));
            else tween.Out(new Vector2(0f, -8f), true);
        }

        void Write()
        {
            bindings = GameInput.bindingsVersion;
            pairs.Clear();
            Add(GameInput.LookKeys(), "virar");
            Add(GameInput.AheadLabel(), "mergulhar");
            Add(GameInput.BackLabel(), "frear");
            Add(GameInput.KeyLabel(GameButton.Interact), "soltar");
            keys.Set(pairs);
            panel.sizeDelta = new Vector2(keys.width + 32f, height);
        }

        void Add(string key, string words)
        {
            pairs.Add(key);
            pairs.Add(words);
        }
    }
}
