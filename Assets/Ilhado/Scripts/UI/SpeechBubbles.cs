using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class SpeechBubbles : MonoBehaviour, IHudElement, IHudLayer
    {
        const float padX = 13f;
        const float padY = 7f;
        const float growSpeed = 7f;
        const int most = 6;

        static readonly Color paper = new Color(0.07f, 0.06f, 0.08f, 0.82f);
        static readonly Color calmText = new Color(1f, 0.95f, 0.84f, 1f);
        static readonly Color angryText = new Color(1f, 0.52f, 0.42f, 1f);

        static SpeechBubbles current;

        class Bubble
        {
            public RectTransform rect;
            public CanvasGroup group;
            public TextMeshProUGUI label;
            public Transform speaker;
            public float lift;
            public float left;
            public float range;
            public float size;
            public float sightTimer;
            public bool covered;
        }

        readonly List<Bubble> bubbles = new List<Bubble>();
        Hud hud;
        RectTransform space;

        public static string lastSpoken { get; private set; }
        public static int spokenCount { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            current = null;
            lastSpoken = null;
            spokenCount = 0;
        }

        public bool isEmpty
        {
            get
            {
                for (int i = 0; i < bubbles.Count; i++) if (bubbles[i].speaker != null) return false;
                return true;
            }
        }

        public void Build(Hud owner)
        {
            hud = owner;
            space = (RectTransform)transform;
            current = this;
        }

        public static void Say(Transform speaker, float lift, string text, float seconds, bool angry, float range)
        {
            lastSpoken = text;
            spokenCount++;
            if (current == null || speaker == null) return;
            Bubble bubble = current.BubbleFor(speaker);
            bubble.speaker = speaker;
            bubble.lift = lift;
            bubble.left = seconds;
            bubble.range = range;
            bubble.size = 0f;
            bubble.sightTimer = 0f;
            bubble.label.text = text;
            bubble.label.color = angry ? angryText : calmText;
            bubble.rect.sizeDelta = UiCoreStyle.Measure(bubble.label, text) + new Vector2(padX * 2f, padY * 2f);
        }

        Bubble BubbleFor(Transform speaker)
        {
            Bubble spare = null;
            for (int i = 0; i < bubbles.Count; i++)
            {
                if (bubbles[i].speaker == speaker) return bubbles[i];
                if (spare == null || bubbles[i].left < spare.left) spare = bubbles[i];
            }
            return spare == null || spare.left > 0f && bubbles.Count < most ? Create() : spare;
        }

        Bubble Create()
        {
            var bubble = new Bubble();
            Image back = UiKit.Panel(space, "Fala", paper, false);
            bubble.rect = back.rectTransform;
            UiKit.Place(bubble.rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(200f, 36f));
            bubble.group = bubble.rect.gameObject.AddComponent<CanvasGroup>();
            bubble.group.blocksRaycasts = false;
            Image tail = UiKit.Panel(bubble.rect, "Ponta", paper, false);
            UiKit.Place(tail.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(10f, 5f));
            bubble.label = UiCoreStyle.Line(UiCoreStyle.Text(bubble.rect, "Texto", string.Empty, UiTheme.smallSize, calmText, TextAlignmentOptions.Center));
            UiKit.Stretch(bubble.label.rectTransform);
            bubble.rect.gameObject.SetActive(false);
            bubbles.Add(bubble);
            return bubble;
        }

        void LateUpdate()
        {
            Camera view = HudProjection.LocalCamera();
            bool active = hud != null && hud.showGameplay && view != null;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            for (int i = 0; i < bubbles.Count; i++)
            {
                Bubble bubble = bubbles[i];
                bool visible = Track(bubble, view, active, dt);
                if (bubble.rect.gameObject.activeSelf != visible) bubble.rect.gameObject.SetActive(visible);
            }
        }

        bool Track(Bubble bubble, Camera view, bool active, float dt)
        {
            if (bubble.speaker == null || bubble.left <= 0f && bubble.size <= 0f)
            {
                bubble.speaker = null;
                bubble.left = 0f;
                return false;
            }
            bubble.left -= dt;
            bubble.size = Mathf.MoveTowards(bubble.size, bubble.left > 0f ? 1f : 0f, dt * growSpeed);
            if (!active) return false;
            Vector3 anchor = bubble.speaker.position + Vector3.up * bubble.lift;
            Vector3 eye = view.transform.position;
            float distance = Vector3.Distance(eye, anchor);
            if (distance > bubble.range) return false;
            bubble.sightTimer -= dt;
            if (bubble.sightTimer <= 0f)
            {
                bubble.sightTimer = 0.25f;
                bubble.covered = Physics.Linecast(eye, anchor + Vector3.down * 0.5f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
            }
            if (bubble.covered || !HudProjection.WorldToLocal(view, space, anchor, out Vector2 place)) return false;
            bubble.rect.anchoredPosition = place;
            float shape = Mathf.SmoothStep(0.6f, 1f, bubble.size) * Mathf.Lerp(1f, 0.72f, Mathf.InverseLerp(6f, bubble.range, distance));
            bubble.rect.localScale = new Vector3(shape, shape, 1f);
            bubble.group.alpha = bubble.size;
            return true;
        }
    }
}
