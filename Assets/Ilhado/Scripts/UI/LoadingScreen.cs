using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class LoadingScreen : UiScreen
    {
        const float tipInterval = 7f;
        const int dotCount = 10;
        const float mapSide = 432f;
        const float worldShare = 0.95f;
        const int grainWidth = 64;
        const int grainHeight = 36;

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
            "Com a vara de pesca, clique olhando para a água. Boia afundou? Clique de novo e use {Fire} para manter a linha na zona verde. Se o peixe correr, solte.",
            "Quer uma roça? Faça uma enxada com madeira e pedra, are a terra, plante e regue. Mato e fazendas abandonadas dão semente.",
            "Segure {Interact} na colheita: você colhe, replanta e segue para a próxima planta sem soltar a tecla.",
            "Corvo tem medo de espantalho, coelho tem medo de cerca. Nenhum dos dois tem medo de você longe.",
            "Planta regada cresce quase três vezes mais rápido. Quando chove, o céu rega por você.",
            "Cada mapa tem seus peixes, e a lagoa não dá os mesmos do mar. Chovendo, eles mordem mais rápido.",
            "A cada dois dias e meio cai uma carga aérea com coisa boa de um mapa sorteado. Todo mundo vê a fumaça, e a tranca leva 75 segundos.",
            "No mapa, clique com o botão direito num lugar para marcar. Dá para dar nome, escolher o ícone e mostrar para o grupo.",
            "Segure {Mark} olhando para um lugar e solte: seu grupo vê a marca por 1 minuto.",
            "Explosivos destroem paredes: madeira cai com 1 C4, pedra com 3 e metal com 6. Balas mal arranham.",
            "Com o martelo na mão, segure o botão de mirar numa peça de metal para subir o nível dela, até o 3.",
            "Tochas e lampiões clareiam a base e não gastam nada. A luz não atravessa parede.",
            "Carros gastam gasolina. Encha o tanque na bomba de um posto ou com um galão.",
            "O galão de gasolina não se gasta: esvaziou, encha de novo na bomba de qualquer posto.",
            "No carro, {Jump} é o freio de mão, {Flashlight} liga os faróis e {Fire} buzina.",
            "{Jump} sobe o helicóptero e {Crouch} desce para pousar. Sem piloto ele cai.",
            "Bateu o helicóptero, ele explode. Se só a hélice encostar em algo, ela quebra e ele cai: pule ou conserte com um kit de reparo.",
            "Segure {Interact} do lado de um veículo para trancar. Só você e seu grupo entram.",
            "Sem máscara de gás, a radiação da Zona Morta mata em segundos. Cada máscara aguenta 3 minutos lá dentro e quebra.",
            "No Abismo, as estradas sobem por rampas até todos os patamares. Siga por elas em vez de escalar o paredão.",
            "Perdido no Abismo? Procure o Véu, o cristal gigante no meio do lago.",
            "Nos castelos do Abismo, derrube primeiro o Capitão Oco: o estandarte dele deixa os outros guardas mais valentes.",
            "Armas mágicas não usam munição. A energia volta sozinha em alguns segundos.",
            "Junte as quatro relíquias de um mapa na Bancada de Trabalho para fazer uma super relíquia.",
            "Quatro geradores viram um industrial na bigorna. Com um supressor, qualquer um deles quase não faz barulho.",
            "Nevasca e tempestade de areia cansam quem fica ao relento. Casas, bases e cavernas protegem.",
            "Luneta vai de 2x a 8x na roda do mouse. Quem está na sua mira vê o reflexo da lente.",
            "Escopeta, revólver e bazuca recarregam uma por vez. Mire ou atire para parar: o que já entrou fica na arma.",
            "A cada 5 dias um chefe gigante aparece. Quem abrir o baú dele ganha uma relíquia.",
            "Chefe vivo não espera na Arena: ele anda pelo mapa atrás dos sobreviventes e não recupera vida. Na sua base ele não te procura, a não ser que você o ataque.",
            "Os altares de feixe roxo invocam 3 gigantes que saltam e se enfurecem. Vá em grupo: fora do círculo você não fere eles, e eles se curam.",
            "Dentro da zona do comerciante ninguém pode atacar outros jogadores.",
            "Aperte {Group} para criar um grupo com seus amigos.",
            "Use /g no chat para falar só com o seu grupo.",
            "Melhorias vão nos espaços Mod. Arraste uma sobre outra igual para subir o nível dela.",
            "Bandagem se faz em qualquer lugar. Munição, ferramentas e baús pedem bancada ou bigorna por perto.",
            "No inventário, clique com o botão direito num item e aperte um número para colocá-lo nessa tecla.",
            "Aperte {Reload} enquanto arrasta um item para girá-lo no inventário.",
            "Na Ilha, a maré da manhã traz garrafas com mapa dentro. O X é de verdade. O dono do baú também era."
        };

        RectTransform content;
        RectTransform mapGroup;
        RectTransform waitGroup;
        TextMeshProUGUI placeLabel;
        TextMeshProUGUI percentLabel;
        TextMeshProUGUI titleLabel;
        TextMeshProUGUI statusLabel;
        TextMeshProUGUI tipLabel;
        RectTransform cancelGroup;
        Image barFill;
        Image[] dots;
        LoadPreview preview;
        Texture2D grain;
        string lastStatus = string.Empty;
        string shownTitle;
        string shownPlace;
        float shownProgress;
        float tail;
        float tipTimer;
        float spin;
        int shownPercent = -1;
        int tipIndex;

        public override bool capturesFocus => false;
        public override bool closeOnEscape => false;

        protected override void Build()
        {
            var middle = new Vector2(0.5f, 0.5f);
            UiKit.Stretch(rect);
            UiCoreStyle.Backdrop(rect);
            BuildGrain();
            content = UiKit.CreateRect("Content", rect);
            UiKit.Place(content, middle, middle, new Vector2(0f, 8f), new Vector2(1200f, 760f));
            placeLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Place", string.Empty, UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center));
            UiKit.Place(placeLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1200f, 32f));
            BuildMap(middle);
            BuildWait(middle);
            titleLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Title", string.Empty, UiTheme.headerSize, UiTheme.text, TextAlignmentOptions.Center));
            statusLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Status", string.Empty, UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center));
            BuildTip();
            BuildCancel();
            GameEvents.connectionStatus += OnConnectionStatus;
        }

        void BuildGrain()
        {
            grain = new Texture2D(grainWidth, grainHeight, TextureFormat.RGBA32, false) { name = "FundoCarregando", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[grainWidth * grainHeight];
            for (int i = 0; i < pixels.Length; i++)
            {
                float roll = WorldNoise.Hash01(i % grainWidth, i / grainWidth, 80);
                float broad = Mathf.PerlinNoise(i % grainWidth * 0.11f + 3f, i / grainWidth * 0.11f + 9f);
                pixels[i] = new Color(0.55f, 0.72f, 0.85f, Mathf.Clamp01(roll * 0.022f + (broad - 0.4f) * 0.07f));
            }
            grain.SetPixels32(pixels);
            grain.Apply(false, true);
            RectTransform holder = UiKit.CreateRect("Grain", rect);
            UiKit.Stretch(holder);
            holder.SetSiblingIndex(1);
            RawImage image = holder.gameObject.AddComponent<RawImage>();
            image.texture = grain;
            image.raycastTarget = false;
        }

        void BuildMap(Vector2 middle)
        {
            mapGroup = UiKit.CreateRect("World", content);
            UiKit.Stretch(mapGroup);
            percentLabel = UiCoreStyle.Line(UiCoreStyle.Text(mapGroup, "Percent", "0%", 68f, UiTheme.text, TextAlignmentOptions.Center));
            percentLabel.fontStyle = FontStyles.Bold;
            UiKit.Place(percentLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(500f, 84f));
            Image frame = UiKit.Panel(mapGroup, "Frame", new Color(0.02f, 0.025f, 0.032f, 1f), false);
            UiKit.Place(frame.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -136f), new Vector2(mapSide + 20f, mapSide + 20f));
            UiKit.Outline(frame.rectTransform, new Color(1f, 1f, 1f, 0.16f), 2f);
            RectTransform picture = UiKit.CreateRect("Map", frame.transform);
            UiKit.Place(picture, middle, middle, Vector2.zero, new Vector2(mapSide, mapSide));
            preview = picture.gameObject.AddComponent<LoadPreview>();
            preview.Build(picture);
            Image bar = UiKit.Bar(mapGroup, "Bar", UiTheme.accent, out barFill);
            UiKit.Place(bar.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -(136f + mapSide + 32f)), new Vector2(mapSide + 20f, 10f));
        }

        void BuildWait(Vector2 middle)
        {
            waitGroup = UiKit.CreateRect("Wait", content);
            UiKit.Stretch(waitGroup);
            TextMeshProUGUI brand = UiCoreStyle.Line(UiCoreStyle.Text(waitGroup, "Brand", "ILHADO", 64f, UiTheme.text, TextAlignmentOptions.Center));
            brand.fontStyle = FontStyles.Bold;
            brand.characterSpacing = 12f;
            UiKit.Place(brand.rectTransform, middle, middle, new Vector2(0f, 150f), new Vector2(1200f, 80f));
            RectTransform spinner = UiKit.CreateRect("Spinner", waitGroup);
            UiKit.Place(spinner, middle, middle, new Vector2(0f, 40f), new Vector2(64f, 64f));
            dots = new Image[dotCount];
            for (int i = 0; i < dots.Length; i++)
            {
                float angle = i * Mathf.PI * 2f / dots.Length;
                Image dot = UiKit.Panel(spinner, "Dot" + i, UiTheme.accent, false);
                dot.sprite = UiCoreStyle.circleSprite;
                UiKit.Place(dot.rectTransform, middle, middle, new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * 26f, new Vector2(9f, 9f));
                dots[i] = dot;
            }
        }

        void BuildTip()
        {
            RectTransform group = UiKit.CreateRect("Tip", rect);
            UiKit.Place(group, Vector2.zero, Vector2.zero, new Vector2(56f, 44f), new Vector2(560f, 118f));
            Image mark = UiKit.Panel(group, "Mark", UiTheme.accent, false);
            UiKit.Place(mark.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(4f, 118f));
            TextMeshProUGUI caption = UiCoreStyle.SectionText(group, "Caption", "Dica");
            UiKit.Place(caption.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, 0f), new Vector2(300f, 22f));
            tipLabel = UiCoreStyle.Text(group, "Text", string.Empty, 19f, UiTheme.textSoft, TextAlignmentOptions.TopLeft);
            UiKit.Place(tipLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -28f), new Vector2(540f, 90f));
        }

        void BuildCancel()
        {
            cancelGroup = UiKit.CreateRect("Cancel", rect);
            UiKit.Place(cancelGroup, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-56f, 44f), new Vector2(360f, 32f));
            TextMeshProUGUI label = UiCoreStyle.Line(UiCoreStyle.Text(cancelGroup, "Label", "<b>Esc</b>  cancelar", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right));
            UiKit.Stretch(label.rectTransform);
        }

        protected override void OnDestroy()
        {
            GameEvents.connectionStatus -= OnConnectionStatus;
            if (grain != null) Destroy(grain);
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
            shownPlace = null;
            shownProgress = 0f;
            shownPercent = -1;
            tail = 0f;
            tipIndex = Random.Range(0, tips.Length);
            tipTimer = tipInterval;
            ShowTip();
            Refresh(0f);
        }

        void ShowTip() => tipLabel.text = GameInput.FillKeys(tips[tipIndex]);

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            tipTimer -= dt;
            if (tipTimer <= 0f)
            {
                tipTimer = tipInterval;
                tipIndex = (tipIndex + 1) % tips.Length;
                ShowTip();
            }
            Refresh(dt);
        }

        void Spin(float dt)
        {
            spin += dt * 8f;
            for (int i = 0; i < dots.Length; i++)
            {
                float phase = Mathf.Repeat(spin - i, dots.Length) / dots.Length;
                dots[i].canvasRenderer.SetAlpha(Mathf.Lerp(1f, 0.15f, phase));
            }
        }

        void Measure(WorldLoader loader, bool building, float dt)
        {
            if (!building) tail += (1f - tail) * (1f - Mathf.Exp(-1.1f * dt));
            float target = building ? loader.plan.progress * worldShare : worldShare + (0.99f - worldShare) * tail;
            shownProgress = Mathf.Max(shownProgress, Mathf.Lerp(shownProgress, target, 1f - Mathf.Exp(-9f * dt)));
            UiKit.Fill(barFill, shownProgress);
            int percent = Mathf.Clamp(Mathf.FloorToInt(shownProgress * 100f + 0.02f), 0, 99);
            if (percent != shownPercent)
            {
                shownPercent = percent;
                percentLabel.text = percent + "%";
            }
            preview.Tick(loader.plan, dt);
        }

        void Refresh(float dt)
        {
            SessionManager session = Game.session;
            WorldLoader loader = WorldLoader.instance;
            SessionState state = session != null ? session.state : SessionState.InGame;
            bool building = loader != null && loader.isOpening;
            bool entering = !building && shownProgress > 0f && state != SessionState.Leaving && state != SessionState.Menu;
            string title;
            string status = string.Empty;
            string place = session != null ? session.worldLabel : string.Empty;
            bool cancellable = building || state == SessionState.Connecting;
            if (building)
            {
                title = loader.plan.label.Length > 0 ? loader.plan.label : "Preparando";
                if (loader.map != null) place = string.IsNullOrEmpty(place) ? loader.map.displayName : loader.map.displayName + "  ·  " + place;
            }
            else if (entering)
            {
                title = Game.world != null && Game.world.isReady ? "Entrando no mundo" : state == SessionState.Connecting ? "Conectando de novo" : "Abrindo o mundo";
                place = shownPlace;
            }
            else if (state == SessionState.Connecting)
            {
                title = "Perguntando ao host qual é o mundo...";
                status = lastStatus;
            }
            else
            {
                title = state == SessionState.Leaving ? "Saindo..." : "Entrando no mundo...";
                status = state == SessionState.Leaving ? lastStatus : string.Empty;
            }
            bool map = building || entering;
            if (map) Measure(loader, building, dt);
            else Spin(dt);
            Arrange(map);
            if (title != shownTitle)
            {
                shownTitle = title;
                titleLabel.text = title;
            }
            if (place != shownPlace)
            {
                shownPlace = place;
                placeLabel.text = place;
            }
            if (statusLabel.text != status) statusLabel.text = status;
            if (cancelGroup.gameObject.activeSelf != cancellable) cancelGroup.gameObject.SetActive(cancellable);
        }

        bool arranged;
        bool mapShown;

        void Arrange(bool map)
        {
            if (arranged && mapShown == map) return;
            arranged = true;
            mapShown = map;
            mapGroup.gameObject.SetActive(map);
            waitGroup.gameObject.SetActive(!map);
            float line = map ? -(136f + mapSide + 32f + 26f) : -410f;
            UiKit.Place(titleLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, line), new Vector2(1200f, 40f));
            UiKit.Place(statusLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, line - 46f), new Vector2(1200f, 32f));
        }
    }
}
