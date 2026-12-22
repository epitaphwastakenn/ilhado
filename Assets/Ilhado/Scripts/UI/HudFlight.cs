using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class HudFlight : MonoBehaviour
    {
        enum Lesson : byte
        {
            None,
            Starting,
            Rise,
            Fly,
            Land
        }

        const string lessonsKey = "Ilhado.HeliLessons";
        const int lessonLimit = 3;
        const float lessonWait = 9.5f;
        const float lessonHeight = 42f;

        static HudFlight instance;

        VehicleHeli heli;
        CanvasGroup landingGroup;
        Image dot;
        TextMeshProUGUI landingLabel;
        CanvasGroup lessonGroup;
        HudSlot lessonSlot;
        int lessonBindings = -1;
        RectTransform lessonPanel;
        TextMeshProUGUI lessonLabel;
        LandingState shownState = LandingState.None;
        Lesson shownLesson = Lesson.None;
        float flown;
        float hovered;
        float boarded;
        bool teaching;
        bool moved;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public static void Show(VehicleHeli heli)
        {
            if (Game.ui == null || Game.ui.hud == null || Game.ui.hud.headless) return;
            if (instance == null)
            {
                RectTransform rect = UiKit.CreateRect("Flight", Game.ui.hud.transform);
                UiKit.Stretch(rect);
                rect.gameObject.AddComponent<Canvas>();
                instance = rect.gameObject.AddComponent<HudFlight>();
                instance.Build();
            }
            instance.Begin(heli);
        }

        void Build()
        {
            RectTransform landing = UiKit.CreateRect("Landing", transform);
            UiKit.Place(landing, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -290f), new Vector2(360f, 34f));
            landingGroup = landing.gameObject.AddComponent<CanvasGroup>();
            landingGroup.alpha = 0f;
            landingLabel = UiCoreStyle.OutlinedText(landing, "Label", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center);
            UiKit.Stretch(landingLabel.rectTransform);
            landingLabel.fontStyle = FontStyles.Bold;
            dot = UiKit.Panel(landing, "Dot", UiTheme.good, false);
            dot.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(12f, 12f));
            Image strip = UiKit.Panel(transform, "Lesson", UiTheme.panel, false);
            lessonPanel = strip.rectTransform;
            UiKit.Place(lessonPanel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(420f, lessonHeight));
            lessonSlot = Game.ui.hud.stack.Add(HudZone.Hotbar, lessonPanel, 8);
            UiKit.Outline(lessonPanel, UiTheme.border, 1f);
            lessonGroup = lessonPanel.gameObject.AddComponent<CanvasGroup>();
            lessonGroup.alpha = 0f;
            lessonLabel = UiCoreStyle.Line(UiKit.Label(lessonPanel, "Text", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(lessonLabel.rectTransform, 16f, 16f, 0f, 0f);
        }

        void Begin(VehicleHeli next)
        {
            heli = next;
            int seen = PlayerPrefs.GetInt(lessonsKey, 0);
            teaching = seen < lessonLimit;
            flown = 0f;
            hovered = 0f;
            moved = false;
            boarded = Time.unscaledTime;
            shownLesson = Lesson.None;
            if (teaching) PlayerPrefs.SetInt(lessonsKey, seen + 1);
        }

        void Update()
        {
            float step = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            bool flying = heli != null && heli.drivenHere && Game.ui != null && Game.ui.hud != null && Game.ui.hud.showGameplay;
            UpdateLanding(flying, step);
            UpdateLesson(flying, step);
        }

        void UpdateLanding(bool flying, float step)
        {
            LandingState state = flying && heli.speed < 9f && heli.input.lift < 0.05f ? heli.landing : LandingState.None;
            landingGroup.alpha = Mathf.MoveTowards(landingGroup.alpha, state != LandingState.None ? 1f : 0f, step * 5f);
            if (state == LandingState.None || state == shownState) return;
            shownState = state;
            landingLabel.text = state == LandingState.Clear ? "Pode pousar" : state == LandingState.Slope ? "Chão inclinado" : state == LandingState.Water ? "Água embaixo" : "Sem espaço para pousar";
            Color tint = state == LandingState.Clear ? UiTheme.good : state == LandingState.Slope ? UiTheme.accent : UiTheme.bad;
            dot.color = tint;
            landingLabel.color = Color.Lerp(tint, Color.white, 0.55f);
            dot.rectTransform.anchoredPosition = new Vector2(-UiCoreStyle.Measure(landingLabel, landingLabel.text).x * 0.5f - 16f, 0f);
        }

        Lesson NextLesson(float step)
        {
            bool ready = teaching && Time.unscaledTime - boarded > lessonWait;
            if (heli.isLanded)
            {
                if (heli.spool < 0.9f) return heli.input.lift > 0.05f && heli.canRun ? Lesson.Starting : Lesson.None;
                return ready && flown < 6f ? Lesson.Rise : Lesson.None;
            }
            flown += step;
            if (heli.speed > 6f) moved = true;
            hovered = heli.speed < 3f && Mathf.Abs(heli.velocity.y) < 1f ? hovered + step : 0f;
            if (!ready) return Lesson.None;
            if (!moved) return heli.altitude < 5f ? Lesson.Rise : Lesson.Fly;
            return hovered > 1.5f && heli.landing == LandingState.Clear ? Lesson.Land : Lesson.None;
        }

        void UpdateLesson(bool active, float step)
        {
            Lesson lesson = active ? NextLesson(step) : Lesson.None;
            bool show = lesson != Lesson.None && lesson == shownLesson;
            lessonGroup.alpha = Mathf.MoveTowards(lessonGroup.alpha, show ? 1f : 0f, step * 5f);
            lessonSlot.Show(lessonGroup.alpha > 0f, lessonHeight);
            bool rebound = show && lessonBindings != GameInput.bindingsVersion;
            if (lesson == Lesson.None || !rebound && (lesson == shownLesson || lessonGroup.alpha > 0f)) return;
            shownLesson = lesson;
            lessonBindings = GameInput.bindingsVersion;
            lessonLabel.text = Words(lesson);
            lessonPanel.sizeDelta = new Vector2(UiCoreStyle.Measure(lessonLabel, lessonLabel.text).x + 40f, lessonHeight);
        }

        static string Words(Lesson lesson)
        {
            switch (lesson)
            {
                case Lesson.Starting: return "Ligando o motor...";
                case Lesson.Rise: return "Segure " + Key(GameInput.RiseLabel()) + " para subir. Solte e ele fica parado no ar";
                case Lesson.Fly: return Key(GameInput.MoveKeys()) + " para voar, " + Key(GameInput.LookKeys()) + " para virar";
                case Lesson.Land: return "Segure " + Key(GameInput.CrouchLabel()) + " para pousar, ele freia sozinho";
                default: return string.Empty;
            }
        }

        static string Key(string label) => "<b>" + UiKit.Colored(label, UiTheme.accent) + "</b>";
    }
}
