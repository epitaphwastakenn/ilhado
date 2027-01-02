using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudAurora : MonoBehaviour, IHudElement, IHudLayer
    {
        const float width = 620f;
        const float side = 18f;
        const float textLeft = 74f;
        const float writeSpeed = 34f;
        const float tail = 5.5f;
        const float fade = 0.4f;
        const float staleSeconds = 12f;

        readonly RectTransform[] bars = new RectTransform[4];
        Hud hud;
        HudSlot slot;
        RectTransform root;
        CanvasGroup group;
        TextMeshProUGUI from;
        TextMeshProUGUI words;
        double heardAt = -1d;
        float age;
        float length;
        float height;
        bool playing;

        public bool isEmpty => !playing;
        public bool isShown => playing && root.gameObject.activeSelf;
        public string text => words != null ? words.text : string.Empty;

        public void Build(Hud owner)
        {
            hud = owner;
            Image back = UiKit.Panel(transform, "Escuta", InventoryUi.WithAlpha(UiTheme.panelSolid, 0.92f), false);
            root = back.rectTransform;
            UiKit.Place(root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(width, 90f));
            slot = hud.stack.AddAlert(root, 0);
            group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            InventoryUi.Frame(root, UiTheme.border, 1f);
            Image stripe = UiKit.Panel(root, "Faixa", AuroraNet.tint, false);
            UiCoreStyle.LeftStripe(stripe.rectTransform, 4f);
            for (int i = 0; i < bars.Length; i++)
            {
                Image bar = UiKit.Panel(root, "Barra", AuroraNet.tint, false);
                bars[i] = bar.rectTransform;
                UiKit.Place(bars[i], new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(26f + i * 9f, 0f), new Vector2(5f, 30f));
            }
            from = UiCoreStyle.Line(UiKit.Label(root, "Origem", string.Empty, UiTheme.tinySize, AuroraNet.tint, TextAlignmentOptions.Left));
            from.fontStyle = FontStyles.Bold;
            UiKit.Place(from.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(textLeft, -9f), new Vector2(width - textLeft - side, 20f));
            words = UiKit.Label(root, "Texto", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.TopLeft);
            words.textWrappingMode = TextWrappingModes.Normal;
            root.gameObject.SetActive(false);
            GameEvents.sessionEnded += Stop;
        }

        void OnDestroy() => GameEvents.sessionEnded -= Stop;

        void Stop()
        {
            playing = false;
            heardAt = -1d;
            slot.Show(false, height);
            hud.stack.Claim(slot, false);
            if (root != null) root.gameObject.SetActive(false);
        }

        void Hear(AuroraNet net)
        {
            AuroraCatch note = net.caught.Value;
            if (note.at <= 0d || note.at == heardAt || net.clock < note.at) return;
            heardAt = note.at;
            if (net.clock - note.at > staleSeconds) return;
            from.text = "ESCUTA   " + AuroraNotes.Of(note.number).from.ToUpper(System.Globalization.CultureInfo.InvariantCulture);
            words.text = AuroraNotes.Write(note.number, net.intel.Value, net.clock);
            float room = width - textLeft - side;
            float tall = UiCoreStyle.Measure(words, words.text, room).y + 4f;
            UiKit.Place(words.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(textLeft, -31f), new Vector2(room, tall));
            height = Mathf.Max(68f, 31f + tall + 11f);
            root.sizeDelta = new Vector2(width, height);
            words.maxVisibleCharacters = 0;
            age = 0f;
            length = words.text.Length / writeSpeed + tail + words.text.Length * 0.018f;
            playing = true;
        }

        void Update()
        {
            AuroraNet net = AuroraNet.instance;
            if (hud == null || !hud.isVisible) return;
            if (net != null && net.isOn) Hear(net);
            else if (playing && age < length - fade) age = length - fade;
            if (!playing) return;
            bool turn = hud.stack.Claim(slot, hud.canSpeak);
            slot.Show(turn, height);
            if (root.gameObject.activeSelf != turn) root.gameObject.SetActive(turn);
            if (!turn) return;
            if (age <= 0f)
            {
                Sfx.Play(SfxId.Notify, 0.45f, 1.35f);
                Sfx.Play(SfxId.ReelClick, 0.6f, 0.7f);
            }
            age += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (age >= length)
            {
                Stop();
                heardAt = net != null ? net.caught.Value.at : -1d;
                return;
            }
            group.alpha = Mathf.Min(Mathf.Clamp01(age / 0.2f), Mathf.Clamp01((length - age) / fade));
            words.maxVisibleCharacters = Mathf.CeilToInt(age * writeSpeed);
            bool talking = words.maxVisibleCharacters < words.text.Length;
            for (int i = 0; i < bars.Length; i++) bars[i].localScale = new Vector3(1f, talking ? 0.25f + 0.75f * Mathf.PerlinNoise(age * 9f, i * 3.7f) : Mathf.MoveTowards(bars[i].localScale.y, 0.18f, Time.unscaledDeltaTime * 4f), 1f);
        }
    }
}
