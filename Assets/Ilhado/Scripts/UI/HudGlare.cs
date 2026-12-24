using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class HudGlare : MonoBehaviour, IHudElement, IHudLayer
    {
        static readonly Color hotColor = new Color(1f, 0.97f, 0.88f, 1f);
        static readonly Color lateColor = new Color(1f, 0.72f, 0.34f, 1f);

        static float pending;

        Hud hud;
        Image veil;
        float seconds;
        float age;
        float strength;

        public static float blindness { get; private set; }
        public static float latest { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pending = 0f;
            blindness = 0f;
            latest = 0f;
        }

        public static void Flash(float amount)
        {
            latest = Mathf.Clamp01(amount);
            pending = Mathf.Max(pending, latest);
        }

        public bool isEmpty => !veil.enabled;

        public void Build(Hud owner)
        {
            hud = owner;
            pending = 0f;
            blindness = 0f;
            veil = UiKit.Panel(transform, "Glare", hotColor, false);
            UiKit.Stretch(veil.rectTransform);
            veil.enabled = false;
        }

        void Update()
        {
            if (pending > 0f)
            {
                strength = Mathf.Max(pending, blindness);
                seconds = Mathf.Lerp(0.7f, 2.1f, strength);
                age = 0f;
                pending = 0f;
            }
            if (Game.localPlayer == null || !Game.localPlayer.isAlive) seconds = 0f;
            age += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            float left = seconds > 0f ? Mathf.Clamp01(1f - age / seconds) : 0f;
            bool shown = left > 0f && hud != null && hud.isVisible && Game.localPlayer != null && Game.localPlayer.isAlive;
            blindness = shown ? strength * (1f - (1f - left) * (1f - left)) : 0f;
            if (veil.enabled != shown) veil.enabled = shown;
            if (!shown) return;
            Color color = Color.Lerp(lateColor, hotColor, Mathf.Clamp01(left * 1.4f - 0.2f));
            color.a = blindness * 0.96f;
            veil.color = color;
        }
    }
}
