using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class AuroraScreen : UiScreen
    {
        const float panelWidth = 660f;
        const float panelHeight = 372f;
        const float side = 20f;
        const float boxHeight = 156f;
        const float gaugeWidth = 292f;
        const float needleLength = 104f;
        const float widest = 54f;
        const float rulerHeight = 40f;
        const float mouseScale = 0.00042f;
        const float cheerSeconds = 0.75f;
        const float riseSeconds = 0.18f;
        const int ticks = 41;

        static readonly Color glass = new Color(0.028f, 0.05f, 0.05f, 1f);
        static readonly Color lamp = new Color(1f, 0.66f, 0.26f, 1f);

        readonly List<string> pairs = new List<string>();
        CanvasGroup group;
        RectTransform panel;
        RectTransform needle;
        RectTransform marker;
        TextMeshProUGUI place;
        TextMeshProUGUI status;
        TextMeshProUGUI percent;
        Image lockFill;
        Image markerImage;
        Image needleImage;
        AuroraWave wave;
        UiHints keys;
        AuroraTone tone;
        AuroraDial dial;
        float ruler;
        float swing;
        float cheer;
        float shown;
        float clicks;
        int mood = -1;
        int shownPercent = -1;
        int bindings = -1;
        bool pad;
        bool sent;

        public int relay { get; private set; }
        public AuroraDial current => dial;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            Image back = UiKit.Panel(rect, "Painel", InventoryUi.WithAlpha(UiTheme.panelSolid, 0.97f));
            panel = back.rectTransform;
            UiKit.Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 96f), new Vector2(panelWidth, panelHeight));
            group = panel.gameObject.AddComponent<CanvasGroup>();
            InventoryUi.Frame(panel, UiTheme.border, 1f);
            Image strip = UiKit.Panel(panel, "Faixa", AuroraNet.tint, false);
            UiKit.Place(strip.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(panelWidth, 3f));
            TextMeshProUGUI title = UiCoreStyle.Line(UiKit.Label(panel, "Titulo", "Alinhar a antena", UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Left));
            title.fontStyle = FontStyles.Bold;
            UiKit.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(side, -12f), new Vector2(250f, 30f));
            place = UiCoreStyle.Line(UiKit.Label(panel, "Lugar", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right));
            UiKit.Place(place.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-side, -12f), new Vector2(350f, 30f));
            BuildGauge();
            BuildScope();
            BuildRuler();
            keys = UiHints.Create(panel);
            keys.rectTransform.anchoredPosition = new Vector2(0f, 12f);
            GameEvents.localDamaged += OnLocalDamaged;
        }

        Image Box(string name, float x, float width)
        {
            Image box = UiKit.Panel(panel, name, glass, false);
            UiKit.Place(box.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -50f), new Vector2(width, boxHeight));
            box.gameObject.AddComponent<RectMask2D>();
            return box;
        }

        void BuildGauge()
        {
            Image face = Box("Mostrador", side, gaugeWidth);
            face.color = new Color(0.9f, 0.86f, 0.74f, 1f);
            var foot = new Vector2(0.5f, 0f);
            for (int i = 0; i <= 20; i++)
            {
                float share = i / 20f;
                bool major = i % 5 == 0;
                Color ink = share > 0.84f ? new Color(0.05f, 0.5f, 0.33f, 1f) : new Color(0.16f, 0.13f, 0.1f, 1f);
                RectTransform arm = UiKit.CreateRect("Traco", face.transform);
                UiKit.Place(arm, foot, new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(4f, needleLength + 14f));
                arm.localRotation = Quaternion.Euler(0f, 0f, Angle(share));
                Image tick = UiKit.Panel(arm, "Marca", ink, false);
                UiKit.Place(tick.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(share > 0.84f ? 5f : major ? 3f : 1.6f, major || share > 0.84f ? 15f : 9f));
            }
            TextMeshProUGUI word = UiCoreStyle.Line(UiKit.Label(face.transform, "Palavra", "SINAL", UiTheme.tinySize, new Color(0.3f, 0.25f, 0.18f, 1f), TextAlignmentOptions.Center));
            word.fontStyle = FontStyles.Bold;
            word.characterSpacing = 6f;
            UiKit.Place(word.rectTransform, foot, foot, new Vector2(0f, 44f), new Vector2(120f, 20f));
            needleImage = UiKit.Panel(face.transform, "Agulha", new Color(0.72f, 0.12f, 0.08f, 1f), false);
            needle = needleImage.rectTransform;
            UiKit.Place(needle, foot, new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(3.4f, needleLength + 6f));
            Image hub = UiKit.Panel(face.transform, "Eixo", new Color(0.13f, 0.12f, 0.11f, 1f), false);
            hub.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(hub.rectTransform, foot, new Vector2(0.5f, 0.5f), new Vector2(0f, 14f), new Vector2(26f, 26f));
            InventoryUi.Frame(face.rectTransform, new Color(0f, 0f, 0f, 0.5f), 3f);
        }

        static float Angle(float share) => Mathf.Lerp(widest, -widest, share);

        void BuildScope()
        {
            float x = side + gaugeWidth + 14f;
            float width = panelWidth - side - x;
            Image box = Box("Tela", x, width);
            for (int i = 1; i < 8; i++)
            {
                Image column = UiKit.Panel(box.transform, "GradeV", new Color(0.4f, 0.95f, 0.78f, 0.09f), false);
                UiKit.Place(column.rectTransform, new Vector2(i / 8f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1f, boxHeight));
            }
            for (int i = 1; i < 4; i++)
            {
                Image row = UiKit.Panel(box.transform, "GradeH", new Color(0.4f, 0.95f, 0.78f, 0.09f), false);
                UiKit.Place(row.rectTransform, new Vector2(0.5f, i / 4f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, 1f));
            }
            RectTransform seat = UiKit.CreateRect("Onda", box.transform);
            UiKit.Stretch(seat, 8f, 8f, 26f, 12f);
            wave = seat.gameObject.AddComponent<AuroraWave>();
            wave.raycastTarget = false;
            percent = UiCoreStyle.Line(UiKit.Label(box.transform, "Quanto", string.Empty, UiTheme.tinySize, AuroraNet.tint, TextAlignmentOptions.Right));
            UiKit.Place(percent.rectTransform, Vector2.one, Vector2.one, new Vector2(-10f, -6f), new Vector2(90f, 20f));
            InventoryUi.Frame(box.rectTransform, new Color(0f, 0f, 0f, 0.5f), 3f);
        }

        void BuildRuler()
        {
            float width = panelWidth - side * 2f;
            Image box = UiKit.Panel(panel, "Regua", glass, false);
            UiKit.Place(box.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -218f), new Vector2(width, rulerHeight));
            box.gameObject.AddComponent<RectMask2D>();
            ruler = width - 28f;
            for (int i = 0; i < ticks; i++)
            {
                bool major = i % 5 == 0;
                Image tick = UiKit.Panel(box.transform, "Marca", new Color(1f, 1f, 1f, major ? 0.5f : 0.22f), false);
                UiKit.Place(tick.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2((i / (ticks - 1f) - 0.5f) * ruler, 4f), new Vector2(major ? 2f : 1.4f, major ? 18f : 11f));
            }
            markerImage = UiKit.Panel(box.transform, "Ponteiro", lamp, false);
            marker = markerImage.rectTransform;
            UiKit.Place(marker, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4f, rulerHeight - 4f));
            InventoryUi.Frame(box.rectTransform, new Color(0f, 0f, 0f, 0.5f), 2f);
            Image bar = UiKit.Bar(panel, "Trava", AuroraNet.tint, out lockFill);
            UiKit.Place(bar.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -266f), new Vector2(width, 10f));
            status = UiCoreStyle.Line(UiKit.Label(panel, "Estado", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Place(status.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -284f), new Vector2(width, 30f));
        }

        protected override void OnDestroy()
        {
            GameEvents.localDamaged -= OnLocalDamaged;
            base.OnDestroy();
        }

        void OnLocalDamaged(DamageInfo damage)
        {
            if (isOpen && (damage.attackerKind == AttackerKind.Enemy || damage.attackerKind == AttackerKind.Player)) Close();
        }

        public void Show(int which)
        {
            AuroraNet net = AuroraNet.instance;
            if (net == null || isOpen) return;
            relay = which;
            dial = new AuroraDial(Random.Range(1, 1 << 24));
            net.TuneRpc(which);
            place.text = net.RelayName(which);
            swing = 0f;
            cheer = 0f;
            clicks = dial.at;
            sent = false;
            mood = -1;
            shownPercent = -1;
            bindings = -1;
            Open();
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            shown = 0f;
            if (tone == null) tone = AuroraTone.Attach(transform);
            tone.Begin();
            Draw(0f);
            Sfx.Play(SfxId.LampSwitch, 0.6f, 1.2f);
        }

        protected override void OnClosed()
        {
            if (tone != null) tone.End();
            if (cheer <= 0f) Sfx.Play(SfxId.LampSwitch, 0.5f, 0.8f);
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            AuroraNet net = AuroraNet.instance;
            PlayerAgent player = Game.localPlayer;
            if (net == null || dial == null || player == null || !player.isAlive)
            {
                Close();
                return;
            }
            if (cheer > 0f)
            {
                cheer -= dt;
                Draw(dt);
                if (cheer <= 0f) Close();
                return;
            }
            if (net.IsAligned(relay) && !sent || net.isOn || net.isResting)
            {
                Close();
                return;
            }
            dial.Step(dt, GameInput.tuneAxis, GameInput.tuneDrag * mouseScale);
            if (Mathf.Abs(dial.at - clicks) > 1f / (ticks - 1f))
            {
                clicks = dial.at;
                Sfx.Play(SfxId.ReelClick, 0.28f, 0.9f + dial.strength * 0.5f);
            }
            if (dial.isDone && !sent)
            {
                sent = true;
                cheer = cheerSeconds;
                net.AlignRpc(relay);
                Sfx.Play(SfxId.AttachOn, 0.8f, 0.9f);
            }
            Draw(dt);
        }

        void Draw(float dt)
        {
            shown = Mathf.Min(1f, shown + dt / riseSeconds);
            float eased = 1f - (1f - shown) * (1f - shown);
            group.alpha = eased;
            panel.anchoredPosition = new Vector2(0f, Mathf.Lerp(50f, 96f, eased));
            float unrest = (1f - dial.strength) * 0.09f + 0.006f;
            float goal = dial.isDone ? 0.97f : dial.strength + (Mathf.PerlinNoise(Time.unscaledTime * 11f, 3f) - 0.5f) * unrest * 2f;
            swing = Mathf.Lerp(swing, Mathf.Clamp01(goal), 1f - Mathf.Exp(-dt * 13f));
            needle.localRotation = Quaternion.Euler(0f, 0f, Angle(swing));
            wave.color = Color.Lerp(lamp, AuroraNet.tint, Mathf.InverseLerp(0.4f, 0.9f, dial.strength));
            wave.Show(dial.isDone ? 1f : dial.strength, dial.offset, dt);
            marker.anchoredPosition = new Vector2((dial.at - 0.5f) * ruler, 0f);
            markerImage.color = dial.inZone ? AuroraNet.tint : lamp;
            UiKit.Fill(lockFill, dial.lock01);
            tone.Hear(dial.isDone ? 1f : dial.strength, dial.isDone ? 0f : dial.offset, dt);
            int number = Mathf.RoundToInt((dial.isDone ? 1f : Mathf.Min(0.99f, dial.strength)) * 100f);
            if (number != shownPercent)
            {
                shownPercent = number;
                percent.text = number + "%";
            }
            int now = dial.isDone ? 4 : dial.inZone ? 3 : dial.strength > 0.5f ? 2 : dial.strength > 0.3f ? 1 : 0;
            if (now != mood)
            {
                mood = now;
                status.text = now == 4 ? "Sinal limpo. Antena no lugar!" : now == 3 ? "Aí! Segure nesse ponto" : now == 2 ? "Quase. Devagar agora" : now == 1 ? "Tem alguma coisa por aqui" : "Só chiado. Gire a antena";
                status.color = now >= 3 ? AuroraNet.tint : now == 2 ? UiTheme.accent : UiTheme.text;
            }
            if (bindings != GameInput.bindingsVersion || pad != GameInput.usingPad) Write();
        }

        void Write()
        {
            bindings = GameInput.bindingsVersion;
            pad = GameInput.usingPad;
            pairs.Clear();
            pairs.Add(pad ? "Analógico" : GameInput.TurnKeys());
            pairs.Add(pad ? "girar a antena" : "ou mouse para girar a antena");
            pairs.Add(GameInput.KeyLabel(GameButton.Pause));
            pairs.Add("sair");
            keys.Set(pairs);
        }
    }
}
