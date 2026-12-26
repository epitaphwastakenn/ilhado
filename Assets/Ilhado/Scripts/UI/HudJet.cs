using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class HudJet : MonoBehaviour
    {
        enum Lesson : byte
        {
            None,
            Starting,
            Run,
            Fly,
            Fight,
            Land,
            Guided,
            Brake
        }

        const string lessonsKey = "Ilhado.JetAulas";
        const int lessonLimit = 3;
        const float lessonWait = 4f;
        const float lessonHeight = 42f;
        const float edgeRoom = 90f;
        const float lowRoom = 130f;
        const int gateCount = 4;
        const float gateStep = 95f;
        const float gateSlope = 0.105f;
        const float gateRadius = 9f;
        const float touchRadius = 7f;
        const float wordRise = 82f;
        const float labelRise = 8f;

        static HudJet instance;

        VehicleJet jet;
        RectTransform nose;
        CanvasGroup noseGroup;
        Image noseRing;
        RectTransform goal;
        CanvasGroup goalGroup;
        CanvasGroup alertGroup;
        TextMeshProUGUI alertLabel;
        RectTransform strip;
        CanvasGroup stripGroup;
        TextMeshProUGUI stripLabel;
        Image stripDot;
        TextMeshProUGUI wordLabel;
        Image wordBack;
        RectTransform touch;
        CanvasGroup touchGroup;
        Image touchRing;
        readonly RectTransform[] gates = new RectTransform[gateCount];
        readonly CanvasGroup[] gateGroups = new CanvasGroup[gateCount];
        readonly Image[] gateRings = new Image[gateCount];
        GlideState shownGlide = GlideState.None;
        CanvasGroup lessonGroup;
        HudSlot lessonSlot;
        RectTransform lessonPanel;
        TextMeshProUGUI lessonLabel;
        Lesson shownLesson = Lesson.None;
        int lessonBindings = -1;
        int shownMeters = -1;
        string shownAlert;
        float flown;
        float boarded;
        bool teaching;
        bool landedOnce;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public static void Show(VehicleJet next)
        {
            if (Game.ui == null || Game.ui.hud == null || Game.ui.hud.headless) return;
            if (instance == null)
            {
                RectTransform rect = UiKit.CreateRect("Jet", Game.ui.hud.transform);
                UiKit.Stretch(rect);
                rect.gameObject.AddComponent<Canvas>();
                instance = rect.gameObject.AddComponent<HudJet>();
                instance.Build();
            }
            instance.Begin(next);
        }

        static RectTransform Ring(Transform parent, string name, float size, Color color, float dotSize, out CanvasGroup group, out Image ring)
        {
            var middle = new Vector2(0.5f, 0.5f);
            RectTransform rect = UiKit.CreateRect(name, parent);
            UiKit.Place(rect, middle, middle, Vector2.zero, new Vector2(size, size));
            group = rect.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            ring = UiKit.Panel(rect, "Anel", color, false);
            ring.sprite = MapIcons.ringSprite;
            UiKit.Stretch(ring.rectTransform);
            if (dotSize <= 0f) return rect;
            Image dot = UiKit.Panel(rect, "Ponto", color, false);
            dot.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(dot.rectTransform, middle, middle, Vector2.zero, new Vector2(dotSize, dotSize));
            return rect;
        }

        void Build()
        {
            var middle = new Vector2(0.5f, 0.5f);
            goal = Ring(transform, "Destino", 46f, new Color(1f, 1f, 1f, 0.85f), 4f, out goalGroup, out _);
            nose = Ring(transform, "Nariz", 24f, UiTheme.accent, 5f, out noseGroup, out noseRing);
            RectTransform alert = UiKit.CreateRect("Alerta", transform);
            UiKit.Place(alert, middle, middle, new Vector2(0f, 150f), new Vector2(620f, 44f));
            alertGroup = alert.gameObject.AddComponent<CanvasGroup>();
            alertGroup.alpha = 0f;
            alertLabel = UiCoreStyle.OutlinedText(alert, "Texto", string.Empty, UiTheme.titleSize, UiTheme.bad, TextAlignmentOptions.Center);
            alertLabel.fontStyle = FontStyles.Bold;
            UiKit.Stretch(alertLabel.rectTransform);
            for (int i = 0; i < gateCount; i++) gates[i] = Ring(transform, "Portal", 40f, UiTheme.good, 0f, out gateGroups[i], out gateRings[i]);
            touch = Ring(transform, "Toque", 40f, UiTheme.good, 7f, out touchGroup, out touchRing);
            strip = UiKit.CreateRect("Pista", transform);
            UiKit.Place(strip, middle, middle, Vector2.zero, new Vector2(180f, 40f));
            stripGroup = strip.gameObject.AddComponent<CanvasGroup>();
            stripGroup.alpha = 0f;
            stripDot = UiKit.Panel(strip, "Ponto", UiTheme.good, false);
            stripDot.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(stripDot.rectTransform, middle, middle, new Vector2(0f, -12f), new Vector2(9f, 9f));
            stripLabel = UiCoreStyle.OutlinedText(strip, "Texto", string.Empty, UiTheme.smallSize, UiTheme.good, TextAlignmentOptions.Center);
            stripLabel.fontStyle = FontStyles.Bold;
            UiKit.Place(stripLabel.rectTransform, middle, middle, new Vector2(0f, labelRise), new Vector2(180f, 24f));
            wordBack = UiKit.Panel(strip, "Fundo", new Color(0.03f, 0.04f, 0.05f, 0.72f), false);
            wordBack.transform.SetAsFirstSibling();
            UiKit.Place(wordBack.rectTransform, middle, middle, new Vector2(0f, wordRise), new Vector2(150f, 62f));
            wordBack.enabled = false;
            wordLabel = UiCoreStyle.OutlinedText(strip, "Palavra", string.Empty, UiTheme.headerSize, UiTheme.good, TextAlignmentOptions.Center);
            wordLabel.fontStyle = FontStyles.Bold;
            UiKit.Place(wordLabel.rectTransform, middle, middle, new Vector2(0f, wordRise + 11f), new Vector2(460f, 36f));
            Image panel = UiKit.Panel(transform, "Licao", UiTheme.panel, false);
            lessonPanel = panel.rectTransform;
            UiKit.Place(lessonPanel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(420f, lessonHeight));
            lessonSlot = Game.ui.hud.stack.Add(HudZone.Hotbar, lessonPanel, 8);
            UiKit.Outline(lessonPanel, UiTheme.border, 1f);
            lessonGroup = lessonPanel.gameObject.AddComponent<CanvasGroup>();
            lessonGroup.alpha = 0f;
            lessonLabel = UiCoreStyle.Line(UiKit.Label(lessonPanel, "Texto", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(lessonLabel.rectTransform, 16f, 16f, 0f, 0f);
        }

        void Begin(VehicleJet next)
        {
            jet = next;
            int seen = SaveFolders.isAutopilot ? 0 : Prefs.GetInt(lessonsKey, 0);
            teaching = seen < lessonLimit;
            flown = 0f;
            landedOnce = false;
            boarded = Time.unscaledTime;
            shownLesson = Lesson.None;
            if (teaching && !SaveFolders.isAutopilot) Prefs.SetInt(lessonsKey, seen + 1);
        }

        void LateUpdate()
        {
            float step = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            bool flying = jet != null && jet.IsSpawned && jet.drivenHere && jet.isRunnable && Game.ui != null && Game.ui.hud != null && Game.ui.hud.showGameplay;
            Camera camera = flying ? HudProjection.LocalCamera() : null;
            Marks(camera, flying && !jet.isLanded, step);
            Alert(flying, step);
            Runway(camera, flying, step);
            Teach(flying, step);
        }

        void Marks(Camera camera, bool air, float step)
        {
            var space = (RectTransform)transform;
            bool armed = jet != null && jet.armament != null && jet.armament.current != null && jet.armament.current.kind != VehicleWeaponKind.DumbBomb;
            Vector3 from = air ? jet.center : Vector3.zero;
            Follow(nose, noseGroup, air && !armed, camera, space, air ? from + jet.transform.forward * 320f : from, step);
            Follow(goal, goalGroup, air, camera, space, air ? from + jet.aim * 320f : from, step);
            if (!air) return;
            Color tint = jet.danger > 0.45f && !jet.isGuided || jet.isStalling ? UiTheme.bad : UiTheme.accent;
            if (noseRing.color != tint) noseRing.color = tint;
        }

        static void Follow(RectTransform mark, CanvasGroup group, bool wanted, Camera camera, RectTransform space, Vector3 world, float step)
        {
            bool seen = HudProjection.WorldToLocal(camera, space, world, out Vector2 at);
            group.alpha = Mathf.MoveTowards(group.alpha, wanted && seen ? 0.9f : 0f, step * 6f);
            if (seen) mark.anchoredPosition = at;
        }

        void Alert(bool flying, float step)
        {
            string text = null;
            if (flying && !jet.isLanded)
            {
                if (jet.danger > 0.45f && !jet.isGuided) text = "SUBA!";
                else if (jet.isStalling) text = "Devagar demais: acelere";
                else if (!jet.canRun) text = "Sem motor: plane até o chão";
                else if (jet.isLost) text = "Voltando para a terra";
            }
            bool pulse = text == null || Mathf.Repeat(Time.unscaledTime * 3f, 1f) < 0.72f;
            alertGroup.alpha = Mathf.MoveTowards(alertGroup.alpha, text != null ? pulse ? 1f : 0.45f : 0f, step * 9f);
            if (text == null || ReferenceEquals(text, shownAlert)) return;
            shownAlert = text;
            alertLabel.text = text;
        }

        void Runway(Camera camera, bool flying, float step)
        {
            AirStrip.Line line = default;
            bool wanted = flying && !jet.isLanded && flown > 8f && AirStrip.Closest(jet.transform.position, out line);
            stripGroup.alpha = Mathf.MoveTowards(stripGroup.alpha, wanted ? 0.95f : 0f, step * 4f);
            GlideState state = wanted ? jet.glide : GlideState.None;
            Path(camera, state, step);
            if (!wanted || camera == null) return;
            var space = (RectTransform)transform;
            Vector3 position = jet.transform.position;
            Vector3 near = state != GlideState.None ? jet.touchPoint : (line.start - position).sqrMagnitude < (line.end - position).sqrMagnitude ? line.start : line.end;
            if (state != shownGlide)
            {
                shownGlide = state;
                wordLabel.text = Word(state);
                wordLabel.color = Tint(state);
                bool told = state != GlideState.None;
                stripDot.enabled = !told;
                wordBack.enabled = told;
                if (told) wordBack.rectTransform.sizeDelta = new Vector2(Mathf.Max(150f, UiCoreStyle.Measure(wordLabel, wordLabel.text).x + 32f), 62f);
                stripLabel.rectTransform.anchoredPosition = new Vector2(0f, told ? wordRise - 16f : labelRise);
                stripLabel.color = told ? UiTheme.text : UiTheme.good;
            }
            int meters = Mathf.RoundToInt(Vector3.Distance(position, near) / 10f) * 10;
            if (meters != shownMeters)
            {
                shownMeters = meters;
                stripLabel.SetText("Pista {0} m", meters);
            }
            Vector3 world = near + Vector3.up * 5f;
            Vector2 half = space.rect.size * 0.5f - new Vector2(edgeRoom, edgeRoom);
            float low = half.y - lowRoom;
            if (!HudProjection.WorldToLocal(camera, space, world, out Vector2 at))
            {
                Vector3 local = camera.transform.InverseTransformPoint(world);
                at = new Vector2(local.x, local.y) * 1000f;
                if (at.sqrMagnitude < 1f) at = Vector2.down * 1000f;
            }
            float over = Mathf.Max(Mathf.Abs(at.x) / Mathf.Max(1f, half.x), Mathf.Abs(at.y) / Mathf.Max(1f, at.y < 0f ? low : half.y));
            strip.anchoredPosition = over > 1f ? at / over : at;
        }

        static string Word(GlideState state)
        {
            switch (state)
            {
                case GlideState.Low: return "BAIXO";
                case GlideState.Good: return "BOM";
                case GlideState.High: return "ALTO";
                case GlideState.Over: return "ALTO DEMAIS: dê a volta";
                case GlideState.Aside: return "ALINHE COM A PISTA";
                default: return string.Empty;
            }
        }

        static Color Tint(GlideState state) => state == GlideState.Low || state == GlideState.Over ? UiTheme.bad : state == GlideState.High || state == GlideState.Aside ? UiTheme.accent : UiTheme.good;

        void Path(Camera camera, GlideState state, float step)
        {
            bool shown = state != GlideState.None && camera != null;
            Color tint = Tint(state);
            var space = (RectTransform)transform;
            Vector3 spot = shown ? jet.touchPoint : Vector3.zero;
            Vector3 back = shown ? Quaternion.Euler(0f, jet.stripYaw, 0f) * Vector3.back : Vector3.back;
            float away = shown ? Vector3.Dot(jet.transform.position - spot, back) : 0f;
            Circle(touch, touchGroup, touchRing, shown && away > 12f, camera, space, spot, touchRadius, 1f, tint, step);
            for (int i = 0; i < gateCount; i++)
            {
                float distance = (i + 1) * gateStep;
                bool ahead = shown && away > distance + 25f;
                Circle(gates[i], gateGroups[i], gateRings[i], ahead, camera, space, spot + back * distance + Vector3.up * (distance * gateSlope), gateRadius, 0.85f, tint, step);
            }
        }

        static void Circle(
            RectTransform mark,
            CanvasGroup group,
            Image ring,
            bool wanted,
            Camera camera,
            RectTransform space,
            Vector3 world,
            float radius,
            float alpha,
            Color tint,
            float step
        )
        {
            Vector2 at = Vector2.zero;
            bool seen = wanted && HudProjection.WorldToLocal(camera, space, world, out at);
            group.alpha = Mathf.MoveTowards(group.alpha, seen ? alpha : 0f, step * 4f);
            if (!seen) return;
            mark.anchoredPosition = at;
            float depth = Mathf.Max(1f, camera.transform.InverseTransformPoint(world).z);
            float size = Mathf.Clamp(radius / (depth * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad)) * space.rect.height, 18f, 170f);
            mark.sizeDelta = new Vector2(size, size);
            if (ring.color != tint) ring.color = tint;
        }

        Lesson Next(float step)
        {
            if (jet.isLanded)
            {
                if (flown > 6f)
                {
                    landedOnce = true;
                    return jet.speed > 4f ? Lesson.Brake : Lesson.None;
                }
                if (jet.spool < 0.9f) return jet.input.move.y > 0.1f && jet.canRun ? Lesson.Starting : Lesson.None;
                return teaching && Time.unscaledTime - boarded > lessonWait && jet.canRun ? Lesson.Run : Lesson.None;
            }
            flown += step;
            if (jet.isGuided) return Lesson.Guided;
            if (!teaching || landedOnce) return Lesson.None;
            if (flown > 16f && jet.glide != GlideState.None) return Lesson.Land;
            if (flown < 9f) return flown > 1.5f ? Lesson.Fly : Lesson.None;
            if (flown < 16f) return Lesson.Fight;
            return flown > 30f && flown < 44f ? Lesson.Land : Lesson.None;
        }

        void Teach(bool active, float step)
        {
            Lesson lesson = active ? Next(step) : Lesson.None;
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
                case Lesson.Run: return "Segure " + Key(GameInput.ForwardKey()) + ": ele acelera e decola sozinho";
                case Lesson.Fly: return "Olhe para onde quer ir: o avião vai atrás";
                case Lesson.Fight: return Key(GameInput.BoostKey()) + " turbo, " + Key(GameInput.AimLabel()) + " olhar em volta, " + Key(GameInput.KeyLabel(GameButton.Reload)) + " trocar de arma";
                case Lesson.Land: return "Para pousar: solte " + Key(GameInput.ForwardKey()) + " e aponte para a pista";
                case Lesson.Guided: return "Pousando: mantenha a pista na tela. " + Key(GameInput.ForwardKey()) + " desiste";
                case Lesson.Brake: return "Freando. " + Key(GameInput.BackKey()) + " freia mais forte";
                default: return string.Empty;
            }
        }

        static string Key(string label) => "<b>" + UiKit.Colored(label, UiTheme.accent) + "</b>";
    }
}
