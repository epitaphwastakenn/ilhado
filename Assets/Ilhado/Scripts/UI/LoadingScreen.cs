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
            "Segure {Crouch} correndo, ao cair de um pulo ou numa descida para deslizar.",
            "Aperte {Prone} para deitar: rastejando, os inimigos só te ouvem a uns 5 metros e te enxergam de bem mais perto.",
            "Uma queda muito alta quebra a perna por 30 segundos. O kit médico conserta na hora; o analgésico tira a dor por 15 segundos.",
            "Aperte {Perspective} para alternar entre primeira e terceira pessoa.",
            "Roupas aumentam o espaço do inventário. Você começa só com as mãos!",
            "Monstros derrubam moedas. Gaste-as no comerciante.",
            "Uma cama define onde você renasce. Proteja-a bem.",
            "Explosivos destroem paredes: madeira cai com 1 C4, pedra com 3 e metal com 6. Balas mal arranham.",
            "Com o martelo na mão, segure o botão de mirar numa peça de metal para subir o nível dela, até o 3.",
            "Tochas e lampiões clareiam a base e não gastam nada. A luz não atravessa parede.",
            "Carros gastam gasolina. Encha o tanque na bomba de um posto ou com um galão.",
            "No carro, {Jump} é o freio de mão, {Flashlight} liga os faróis e {Fire} buzina.",
            "{Jump} sobe o helicóptero e {Crouch} desce para pousar. Sem piloto ele cai.",
            "Bateu o helicóptero, ele explode. Se só a hélice encostar em algo, ela quebra e ele cai: pule ou conserte com um kit de reparo.",
            "Segure {Interact} do lado de um veículo para trancar. Só você e seu grupo entram.",
            "Sem máscara de gás, a radiação da Zona Morta mata em segundos. Cada máscara aguenta 3 minutos lá dentro e quebra.",
            "Nevasca e tempestade de areia cansam quem fica ao relento. Casas, bases e cavernas protegem.",
            "Luneta vai de 2x a 8x na roda do mouse. Quem está na sua mira vê o reflexo da lente.",
            "Escopeta, revólver e bazuca recarregam uma por vez. Mire ou atire para parar: o que já entrou fica na arma.",
            "A cada 5 dias um chefe gigante aparece. Quem abrir o baú dele ganha uma relíquia.",
            "Chefe vivo não espera na Arena: ele anda pelo mapa atrás dos sobreviventes e não recupera vida.",
            "Os altares de feixe roxo invocam 3 gigantes que saltam e se enfurecem. Vá em grupo: fora do círculo você não fere eles, e eles se curam.",
            "Dentro da zona do comerciante ninguém pode atacar outros jogadores.",
            "Aperte {Group} para criar um grupo com seus amigos.",
            "Use /g no chat para falar só com o seu grupo.",
            "Melhorias vão nos espaços Mod. Arraste uma sobre outra igual para subir o nível dela.",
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
            UiCoreStyle.Backdrop(rect);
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
            titleLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Title", string.Empty, UiTheme.headerSize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Place(titleLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(1200f, 44f));
            statusLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Status", string.Empty, UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center));
            UiKit.Place(statusLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, -78f), new Vector2(1200f, 32f));
            cancelLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Cancel", "O mundo é gerado no seu computador: a tela pode parar por até um minuto. Esc para cancelar.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center));
            UiKit.Place(cancelLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, -116f), new Vector2(1200f, 28f));
            tipLabel = UiCoreStyle.Text(rect, "Tip", string.Empty, UiTheme.bodySize, UiTheme.textSoft, TextAlignmentOptions.Center);
            UiKit.Place(tipLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(1300f, 70f));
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
            Refresh();
        }

        void ShowTip() => tipLabel.text = GameInput.FillKeys(tips[tipIndex]);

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
                    bool built = Game.world != null && Game.world.isReady;
                    title = built ? "Entrando no mundo..." : "Conectando...";
                    status = built ? "Recebendo o que já aconteceu por aqui..." : lastStatus;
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
