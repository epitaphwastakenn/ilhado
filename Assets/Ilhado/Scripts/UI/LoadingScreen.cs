using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class LoadingScreen : UiScreen
    {
        public float tipInterval = 6f;
        public int dotCount = 10;

        static readonly string[] tips =
        {
            "Segure {LeanLeft} ou {LeanRight} para espiar pelas quinas. Em terceira pessoa a câmera troca de ombro.",
            "Segure agachar correndo, ao cair de um pulo ou numa descida para deslizar.",
            "Aperte {Prone} para deitar: rastejando, os inimigos só te ouvem a uns 5 metros e te enxergam de bem mais perto.",
            "Uma queda muito alta quebra a perna por 30 segundos. O kit médico conserta na hora.",
            "Aperte {Perspective} para alternar entre primeira e terceira pessoa.",
            "Roupas aumentam o espaço do inventário. Você começa só com as mãos!",
            "Monstros derrubam moedas. Gaste-as no comerciante da ilha.",
            "Uma cama define onde você renasce. Proteja-a bem.",
            "Explosivos destroem paredes. Balas mal arranham.",
            "A cada 5 dias um chefe gigante aparece. Quem abrir o baú dele ganha uma relíquia.",
            "A cada 2 minutos, a relíquia revela no mapa de todos a posição de quem a carrega.",
            "Dentro da zona do comerciante ninguém pode atacar outros jogadores.",
            "Aperte {Group} para criar um grupo com seus amigos.",
            "Use /g no chat para falar só com o seu grupo.",
            "Upgrades vão nos slots de mod. Balas magnéticas fazem curva até os inimigos!",
            "Bandagem se faz em qualquer lugar. Munição, ferramentas e baús pedem bancada ou bigorna por perto.",
            "No inventário, clique com o botão direito num item e aperte um número para colocá-lo nessa tecla.",
            "Aperte {Reload} enquanto arrasta um item para girá-lo no inventário."
        };

        TextMeshProUGUI titleLabel;
        TextMeshProUGUI statusLabel;
        TextMeshProUGUI tipLabel;
        TextMeshProUGUI cancelLabel;
        RectTransform spinner;
        Image[] dots;
        UiCoreTween tween;
        RectTransform content;
        string lastStatus = string.Empty;
        string shownTitle;
        float tipTimer;
        float spin;
        int tipIndex;

        public override bool capturesFocus => false;
        public override bool closeOnEscape => false;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            Image background = UiKit.Panel(rect, "Background", new Color(0.04f, 0.05f, 0.06f, 1f));
            UiKit.Stretch(background.rectTransform);
            Image glow = UiKit.Panel(rect, "Glow", new Color(0.98f, 0.72f, 0.22f, 0.06f), false);
            glow.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(glow.rectTransform);
            Image fade = UiKit.Panel(rect, "Fade", new Color(0f, 0f, 0f, 0.65f), false);
            fade.sprite = UiCoreStyle.verticalFadeSprite;
            UiKit.Stretch(fade.rectTransform);
            content = UiKit.CreateRect("Content", rect);
            UiKit.Place(content, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200f, 360f));
            TextMeshProUGUI brand = UiCoreStyle.Line(UiCoreStyle.Text(content, "Brand", "ILHADO", 64f, UiTheme.text, TextAlignmentOptions.Center));
            brand.fontStyle = FontStyles.Bold;
            brand.characterSpacing = 12f;
            UiKit.Place(brand.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1200f, 80f));
            spinner = UiKit.CreateRect("Spinner", content);
            UiKit.Place(spinner, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(64f, 64f));
            dots = new Image[Mathf.Max(3, dotCount)];
            for (int i = 0; i < dots.Length; i++)
            {
                float angle = i * Mathf.PI * 2f / dots.Length;
                Image dot = UiKit.Panel(spinner, "Dot" + i, UiTheme.accent, false);
                dot.sprite = UiCoreStyle.circleSprite;
                UiKit.Place(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * 26f, new Vector2(9f, 9f));
                dots[i] = dot;
            }
            titleLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Title", string.Empty, UiTheme.headerSize + 4f, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Place(titleLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(1200f, 44f));
            statusLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Status", string.Empty, UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center));
            UiKit.Place(statusLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, -78f), new Vector2(1200f, 32f));
            cancelLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Cancel", "Esc para cancelar", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center));
            UiKit.Place(cancelLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, -116f), new Vector2(600f, 28f));
            tipLabel = UiCoreStyle.Text(rect, "Tip", string.Empty, UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(tipLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(1300f, 70f));
            tween = UiCoreTween.Attach(content, 0.2f);
            GameEvents.connectionStatus += OnConnectionStatus;
        }

        protected override void OnDestroy()
        {
            GameEvents.connectionStatus -= OnConnectionStatus;
            base.OnDestroy();
        }

        void OnConnectionStatus(string status)
        {
            lastStatus = status ?? string.Empty;
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            shownTitle = null;
            tipIndex = Random.Range(0, tips.Length);
            tipTimer = tipInterval;
            ShowTip();
            tween.In(new Vector2(0f, -12f));
            Refresh();
        }

        void ShowTip() => tipLabel.text = "Dica: " + GameInput.FillKeys(tips[tipIndex]);

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            spin += dt * 8f;
            for (int i = 0; i < dots.Length; i++)
            {
                float phase = Mathf.Repeat(spin - i, dots.Length) / dots.Length;
                dots[i].canvasRenderer.SetAlpha(Mathf.Lerp(1f, 0.15f, phase));
            }
            tipTimer -= dt;
            if (tipTimer <= 0f)
            {
                tipTimer = tipInterval;
                tipIndex = (tipIndex + 1) % tips.Length;
                ShowTip();
            }
            Refresh();
        }

        void Refresh()
        {
            SessionManager session = Game.session;
            SessionState state = session != null ? session.state : SessionState.InGame;
            string title;
            string status = string.Empty;
            bool cancellable = false;
            switch (state)
            {
                case SessionState.Connecting:
                    title = "Conectando...";
                    status = lastStatus;
                    cancellable = true;
                    break;
                case SessionState.Starting:
                    title = "Criando o mundo...";
                    status = lastStatus;
                    break;
                case SessionState.Leaving:
                    title = "Saindo...";
                    status = lastStatus;
                    break;
                default:
                    title = Game.world == null || !Game.worldReady ? "Gerando o mundo..." : "Entrando no mundo...";
                    MapDefinition map = Game.world != null ? Game.world.map : null;
                    if (map != null) status = map.displayName;
                    break;
            }
            if (title != shownTitle)
            {
                shownTitle = title;
                titleLabel.text = title;
            }
            if (statusLabel.text != status) statusLabel.text = status;
            if (cancelLabel.gameObject.activeSelf != cancellable) cancelLabel.gameObject.SetActive(cancellable);
        }
    }
}
