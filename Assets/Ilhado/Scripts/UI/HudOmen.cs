using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudOmen : MonoBehaviour, IHudElement, IHudLayer
    {
        const float writeSpeed = 34f;
        const float fadeIn = 0.6f;
        const float fadeOut = 1.4f;

        public float hold = 5.5f;

        static readonly Color voiceColor = new Color(1f, 0.79f, 0.72f, 1f);
        static readonly Color hintColor = new Color(0.95f, 0.72f, 0.66f, 1f);
        static readonly Color lineColor = new Color(0.86f, 0.3f, 0.26f, 0.75f);

        Hud hud;
        RectTransform root;
        CanvasGroup group;
        RectTransform topLine;
        RectTransform bottomLine;
        TextMeshProUGUI voice;
        TextMeshProUGUI hint;
        string pending;
        HudSlot slot;
        float age;
        float length;
        bool playing;

        public bool isShowing => playing;
        public string text => voice != null ? voice.text : null;

        public bool isEmpty => !root.gameObject.activeSelf;

        public void Build(Hud owner)
        {
            hud = owner;
            root = UiKit.CreateRect("Root", transform);
            UiKit.Place(root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1080f, 96f));
            slot = hud.stack.AddAlert(root, 3);
            group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            for (int side = -1; side <= 1; side += 2)
            {
                Image shade = UiKit.Panel(root, side < 0 ? "SombraE" : "SombraD", new Color(0.05f, 0.01f, 0.02f, 0.62f), false);
                shade.sprite = UiCoreStyle.horizontalFadeSprite;
                UiKit.Place(shade.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(540f, 96f));
                shade.rectTransform.localScale = new Vector3(side, 1f, 1f);
            }
            topLine = AddLine("LinhaCima", 46f);
            bottomLine = AddLine("LinhaBaixo", -46f);
            voice = UiCoreStyle.Line(UiCoreStyle.OutlinedText(root, "Voz", string.Empty, UiTheme.headerSize, voiceColor, TextAlignmentOptions.Center));
            voice.fontStyle = FontStyles.Italic;
            UiKit.Place(voice.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 12f), new Vector2(1060f, 42f));
            hint = UiCoreStyle.Line(UiCoreStyle.OutlinedText(root, "Dica", "Algo desperta na Arena quando a noite cair, e não vai ficar por lá.", UiTheme.smallSize, hintColor, TextAlignmentOptions.Center));
            UiKit.Place(hint.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -24f), new Vector2(1060f, 26f));
            root.gameObject.SetActive(false);
            GameEvents.nightOmen += OnOmen;
            GameEvents.sessionEnded += OnSessionEnded;
        }

        RectTransform AddLine(string lineName, float y)
        {
            Image line = UiKit.Panel(root, lineName, lineColor, false);
            UiKit.Place(line.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(720f, 2f));
            return line.rectTransform;
        }

        void OnDestroy()
        {
            GameEvents.nightOmen -= OnOmen;
            GameEvents.sessionEnded -= OnSessionEnded;
        }

        void OnOmen(string line)
        {
            pending = line;
        }

        void OnSessionEnded()
        {
            pending = null;
            Stop();
        }

        void Stop()
        {
            playing = false;
            if (slot != null)
            {
                slot.Show(false, 0f);
                hud.stack.Claim(slot, false);
            }
            if (root != null) root.gameObject.SetActive(false);
        }

        void Begin(string line)
        {
            pending = null;
            voice.text = "“" + line + "”";
            voice.maxVisibleCharacters = 0;
            age = 0f;
            length = fadeIn + voice.text.Length / writeSpeed + hold + fadeOut;
            playing = true;
            slot.Show(true, 96f);
            root.gameObject.SetActive(true);
            Apply();
            Sfx.Play(SfxId.NightOmen, 0.9f, 1f);
        }

        void Update()
        {
            bool visible = hud != null && hud.isVisible;
            bool clear = visible && hud.canSpeak;
            if (pending != null && clear && hud.stack.Claim(slot, true)) Begin(pending);
            if (!playing) return;
            bool turn = hud.stack.Claim(slot, clear);
            slot.Show(turn, 96f);
            if (root.gameObject.activeSelf != turn) root.gameObject.SetActive(turn);
            if (visible && !turn) return;
            age += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (age >= length || !visible)
            {
                Stop();
                return;
            }
            Apply();
        }

        void Apply()
        {
            float enter = Mathf.Clamp01(age / fadeIn);
            float exit = Mathf.Clamp01((length - age) / fadeOut);
            group.alpha = Mathf.Min(enter, exit);
            voice.maxVisibleCharacters = Mathf.FloorToInt(Mathf.Max(0f, age - fadeIn * 0.6f) * writeSpeed);
            float written = Mathf.Clamp01((age - fadeIn) * writeSpeed / Mathf.Max(1, voice.text.Length));
            hint.alpha = Mathf.Clamp01((written - 0.7f) / 0.3f) * 0.9f;
            float width = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(age / 1.4f));
            topLine.localScale = new Vector3(width, 1f, 1f);
            bottomLine.localScale = new Vector3(width, 1f, 1f);
        }
    }
}
