using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudDecree : MonoBehaviour, IHudElement, IHudLayer
    {
        const float writeSpeed = 30f;
        const float hold = 1.15f;
        const float fade = 0.55f;
        const float height = 236f;

        Hud hud;
        RectTransform root;
        CanvasGroup group;
        TextMeshProUGUI voice;
        RectTransform[] lines;
        Image[] strokes;
        float age;
        float length;
        bool playing;

        public bool isEmpty => !playing;

        public void Build(Hud owner)
        {
            hud = owner;
            root = UiKit.CreateRect("Root", transform);
            UiKit.Place(root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, height), new Vector2(1100f, 90f));
            group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            lines = new RectTransform[2];
            strokes = new Image[2];
            for (int i = 0; i < 2; i++)
            {
                strokes[i] = UiKit.Panel(root, i == 0 ? "TracoE" : "TracoD", Color.white, false);
                strokes[i].sprite = UiCoreStyle.horizontalFadeSprite;
                lines[i] = strokes[i].rectTransform;
                UiKit.Place(lines[i], new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, -30f), new Vector2(300f, 2f));
            }
            voice = UiCoreStyle.Line(UiCoreStyle.OutlinedText(root, "Voz", string.Empty, 44f, Color.white, TextAlignmentOptions.Center));
            voice.fontStyle = FontStyles.SmallCaps | FontStyles.Bold;
            voice.characterSpacing = 9f;
            UiKit.Place(voice.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 6f), new Vector2(1080f, 60f));
            root.gameObject.SetActive(false);
            GameEvents.proclaimed += OnProclaimed;
            GameEvents.sessionEnded += Stop;
        }

        void OnDestroy()
        {
            GameEvents.proclaimed -= OnProclaimed;
            GameEvents.sessionEnded -= Stop;
        }

        void OnProclaimed(string line, Color color)
        {
            if (hud == null || !hud.isVisible || string.IsNullOrEmpty(line)) return;
            voice.text = line;
            voice.color = Color.Lerp(color, Color.white, 0.25f);
            voice.maxVisibleCharacters = 0;
            for (int i = 0; i < strokes.Length; i++) strokes[i].color = new Color(color.r, color.g, color.b, 0.8f);
            age = 0f;
            length = line.Length / writeSpeed + hold + fade;
            playing = true;
            root.gameObject.SetActive(true);
            Apply();
        }

        void Stop()
        {
            playing = false;
            if (root != null) root.gameObject.SetActive(false);
        }

        void Update()
        {
            if (!playing) return;
            age += Mathf.Min(Time.deltaTime, 0.1f);
            if (age >= length || hud == null || !hud.isVisible)
            {
                Stop();
                return;
            }
            Apply();
        }

        void Apply()
        {
            float exit = Mathf.Clamp01((length - age) / fade);
            group.alpha = Mathf.Min(Mathf.Clamp01(age / 0.12f), exit) * (hud.canSpeak ? 1f : 0f);
            voice.maxVisibleCharacters = Mathf.CeilToInt(age * writeSpeed);
            float width = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(age / 0.5f));
            for (int i = 0; i < lines.Length; i++) lines[i].localScale = new Vector3(i == 0 ? -width : width, 1f, 1f);
            root.localScale = Vector3.one * Mathf.Lerp(1.06f, 1f, Mathf.Clamp01(age / 0.25f));
        }
    }
}
