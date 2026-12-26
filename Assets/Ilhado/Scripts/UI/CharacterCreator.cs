using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class CharacterCreator : UiScreen, IMenuFocus
    {
        public float margin = 34f;
        public float gap = 14f;
        public float headerHeight = 92f;
        public float footerHeight = 92f;
        public float sectionWidth = 252f;
        public float optionWidth = 752f;
        public float presetWidth = 168f;
        public float cardWidth = 136f;
        public float cardGap = 9f;
        public string[] casualOutfit = { "camiseta", "calca_jeans" };
        public string[] armedOutfit = { "jaqueta", "calca_cargo", "colete_tatico", "mochila_viagem", "capacete" };

        const float captionHeight = 36f;
        const float outfitHeight = 54f;
        const float viewHeight = 66f;
        const float tabHeight = 46f;
        const float iconDelay = 0.3f;
        const int longestPast = 60;

        static readonly PortraitFrame presetFrame = new PortraitFrame(20f, 3f, 0f, 1.6f, 0.92f);
        static readonly string[] summerOutfit = { "camiseta", "bermuda" };
        static readonly string[] outfitNames = { "Sem roupa", "Com roupa", "Equipado" };

        readonly List<CreatorCard> cards = new List<CreatorCard>();
        readonly List<Button> tabButtons = new List<Button>();
        readonly List<CreatorColorRow> colorRows = new List<CreatorColorRow>();
        readonly List<CharacterProfile> past = new List<CharacterProfile>();
        readonly CreatorCard[] presetCards = new CreatorCard[GameSettings.lookPresetCount];
        readonly Button[] presetUse = new Button[GameSettings.lookPresetCount];
        readonly Button[] presetKeep = new Button[GameSettings.lookPresetCount];
        readonly System.Random random = new System.Random();

        CreatorCard[] sectionCards;
        int[] openTabs;
        UiCoreTween tween;
        RectTransform content;
        TMP_InputField nameField;
        RectTransform sectionList;
        RectTransform optionPanel;
        RectTransform tabStrip;
        RectTransform cardFrame;
        RectTransform cardList;
        ScrollRect cardScroll;
        RectTransform colorArea;
        CreatorChoiceRow extraRow;
        RectTransform stageColumn;
        RectTransform stageArea;
        RawImage stagePicture;
        RectTransform stageGlow;
        RectTransform floorShadow;
        CreatorChoiceRow outfitRow;
        RectTransform viewBar;
        RectTransform presetList;
        Button undoButton;
        Button combineButton;
        Button saveButton;

        CharacterStage stage;
        CharacterPortraits portraits;
        CharacterProfile profile;
        CharacterProfile thumbKey;
        string savedName;
        int sectionIndex;
        int wantedOutfit;
        int shownOutfit = -1;
        int shownCards;
        Vector2 laidOut;
        float iconTimer;
        bool thumbsStale;
        bool wasAsking;
        System.Action<CharacterModel> undress;
        System.Action<CharacterModel> dressCasual;
        System.Action<CharacterModel> dressSummer;

        public CatalogSection[] sections => CharacterCatalog.sections;
        public CharacterProfile current => profile;
        public CatalogTab tab => sections[sectionIndex].tabs[openTabs[sectionIndex]];
        public CharacterStage preview => stage;
        public bool isBusy => portraits != null && portraits.isBusy || iconTimer > 0f || stage != null && !stage.isSettled;
        public bool hasChanges => !profile.Equals(GameSettings.profile.Sanitized()) || nameField.text.Trim() != savedName;
        public override bool closeOnEscape => !hasChanges;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            Image page = UiKit.Panel(rect, "Page", CreatorStyle.page);
            UiKit.Stretch(page.rectTransform);
            content = UiKit.CreateRect("Content", rect);
            UiKit.Stretch(content);
            openTabs = new int[sections.Length];
            undress = model => CharacterStage.Dress(model, null);
            dressCasual = model => CharacterStage.Dress(model, casualOutfit);
            dressSummer = model => CharacterStage.Dress(model, summerOutfit);
            BuildHeader();
            BuildSections();
            BuildOptions();
            BuildStage();
            BuildPresets();
            BuildFooter();
            tween = UiCoreTween.Attach(content, 0.16f);
        }

        void BuildHeader()
        {
            TextMeshProUGUI title = UiCoreStyle.Line(UiCoreStyle.Text(content, "Title", "PERSONAGEM", UiTheme.headerSize, UiTheme.text, TextAlignmentOptions.Left));
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 2f;
            CreatorStyle.FitText(title, UiTheme.bodySize, UiTheme.headerSize);
            UiCoreStyle.TopLeft(title.rectTransform, margin, 20f, sectionWidth, 48f);
            Image accent = UiKit.Panel(content, "Accent", UiTheme.accent, false);
            UiCoreStyle.TopLeft(accent.rectTransform, margin + 2f, 70f, 96f, 4f);
            float left = margin + sectionWidth + gap;
            TextMeshProUGUI label = UiCoreStyle.Line(UiKit.Label(content, "NameLabel", "Nome", UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Left));
            UiCoreStyle.TopLeft(label.rectTransform, left + 4f, 24f, 70f, 46f);
            nameField = UiKit.InputField(content, "Name", "Sobrevivente", UiTheme.bodySize);
            nameField.lineType = TMP_InputField.LineType.SingleLine;
            nameField.richText = false;
            nameField.characterLimit = 20;
            nameField.onValidateInput = ValidateNameCharacter;
            UiCoreStyle.TopLeft((RectTransform)nameField.transform, left + 76f, 24f, 340f, 46f);
        }

        void BuildSections()
        {
            sectionList = UiKit.CreateRect("Sections", content);
            sectionCards = new CreatorCard[sections.Length];
            for (int i = 0; i < sections.Length; i++)
            {
                int index = i;
                CreatorCard card = CreatorCard.Create(sectionList, sections[i].title, true, UiTheme.bodySize);
                card.Bind(i, sections[i].title);
                card.button.onClick.AddListener(() => ShowSection(index));
                sectionCards[i] = card;
            }
        }

        void BuildOptions()
        {
            Image panel = UiKit.Panel(content, "Options", UiTheme.panelSolid);
            optionPanel = panel.rectTransform;
            UiKit.Outline(optionPanel, UiTheme.border);
            tabStrip = UiKit.CreateRect("Tabs", optionPanel);
            RectTransform list = UiKit.ScrollList(optionPanel, "Cards", out cardScroll);
            cardFrame = (RectTransform)cardScroll.transform;
            cardScroll.scrollSensitivity = 46f;
            Destroy(list.GetComponent<VerticalLayoutGroup>());
            Destroy(list.GetComponent<ContentSizeFitter>());
            cardList = list;
            colorArea = UiKit.CreateRect("ColorArea", optionPanel);
            extraRow = new CreatorChoiceRow(colorArea, "Extra", PickExtra);
        }

        void BuildStage()
        {
            stageColumn = UiKit.CreateRect("Stage", content);
            stageArea = UiKit.CreateRect("View", stageColumn);
            stageArea.gameObject.AddComponent<RectMask2D>();
            Image glow = UiKit.Panel(stageArea, "Glow", new Color(0.4f, 0.5f, 0.62f, 0.62f), false);
            glow.sprite = CreatorStyle.glowSprite;
            stageGlow = glow.rectTransform;
            Image shadow = UiKit.Panel(stageArea, "Floor", new Color(0f, 0f, 0f, 0.62f), false);
            shadow.sprite = CreatorStyle.glowSprite;
            floorShadow = shadow.rectTransform;
            stagePicture = UiKit.CreateRect("Picture", stageArea).gameObject.AddComponent<RawImage>();
            stagePicture.color = Color.clear;
            UiKit.Stretch(stagePicture.rectTransform);
            CreatorStageInput input = stagePicture.gameObject.AddComponent<CreatorStageInput>();
            input.dragged += DragStage;
            input.scrolled += ZoomStage;
            outfitRow = new CreatorChoiceRow(stageColumn, "Outfits", PickOutfit);
            viewBar = UiKit.CreateRect("Buttons", stageColumn);
            AddViewIcon(UiIcon.Left, 0f, () => TurnStage(45f));
            AddViewIcon(UiIcon.Right, 60f, () => TurnStage(-45f));
            AddViewIcon(UiIcon.Minus, 126f, () => ZoomStage(-2f));
            AddViewIcon(UiIcon.Plus, 186f, () => ZoomStage(2f));
            AddViewButton("Corpo", 252f, 104f, () => LookAt(CharacterCatalog.wholeBody));
            AddViewButton("Rosto", 362f, 104f, () => LookAt(CharacterCatalog.closeFace));
        }

        void AddViewIcon(UiIcon icon, float left, UnityEngine.Events.UnityAction action)
        {
            Button button = UiCoreStyle.IconButton(viewBar, icon.ToString(), icon, action, 18f);
            UiCoreStyle.TopLeft((RectTransform)button.transform, left, 0f, 54f, 44f);
        }

        void AddViewButton(string caption, float left, float width, UnityEngine.Events.UnityAction action)
        {
            Button button = UiCoreStyle.Button(viewBar, caption, caption, action, UiTheme.smallSize);
            UiCoreStyle.TopLeft((RectTransform)button.transform, left, 0f, width, 44f);
        }

        void BuildPresets()
        {
            presetList = UiKit.CreateRect("Presets", content);
            TextMeshProUGUI title = UiCoreStyle.SectionText(presetList, "Title", "Modelos salvos");
            UiCoreStyle.TopLeft(title.rectTransform, 0f, 0f, presetWidth, 24f);
            for (int i = 0; i < presetCards.Length; i++)
            {
                int slot = i;
                CreatorCard card = CreatorCard.Create(presetList, "Preset" + (i + 1), false, UiTheme.smallSize);
                card.button.onClick.AddListener(() => PressPreset(slot));
                presetCards[i] = card;
                presetUse[i] = UiCoreStyle.Button(presetList, "Use" + (i + 1), "Usar", () => UsePreset(slot), UiTheme.smallSize);
                presetKeep[i] = UiCoreStyle.Button(presetList, "Keep" + (i + 1), "Guardar", () => KeepPreset(slot), UiTheme.smallSize);
            }
        }

        void BuildFooter()
        {
            Button randomButton = UiCoreStyle.Button(content, "Random", "Aleatório", Randomize);
            UiKit.Place((RectTransform)randomButton.transform, Vector2.zero, Vector2.zero, new Vector2(margin, 22f), new Vector2(sectionWidth, 54f));
            undoButton = UiCoreStyle.Button(content, "Undo", "Desfazer", Undo);
            UiKit.Place((RectTransform)undoButton.transform, Vector2.zero, Vector2.zero, new Vector2(margin + sectionWidth + gap, 22f), new Vector2(170f, 54f));
            combineButton = UiCoreStyle.Button(content, "Combine", "Combinar", Combine);
            UiKit.Place((RectTransform)combineButton.transform, Vector2.zero, Vector2.zero, new Vector2(margin + sectionWidth + gap + 182f, 22f), new Vector2(170f, 54f));
            saveButton = UiCoreStyle.AccentButton(content, "Save", "Salvar", Save);
            UiKit.Place((RectTransform)saveButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-margin, 22f), new Vector2(240f, 54f));
            Button backButton = UiCoreStyle.Button(content, "Back", "Voltar", Leave);
            UiKit.Place((RectTransform)backButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-margin - 252f, 22f), new Vector2(160f, 54f));
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            profile = GameSettings.profile.Sanitized();
            nameField.text = GameSettings.playerName;
            savedName = nameField.text.Trim();
            past.Clear();
            wasAsking = false;
            EnsureStage();
            laidOut = Vector2.zero;
            shownOutfit = -1;
            wantedOutfit = 0;
            for (int i = 0; i < openTabs.Length; i++) openTabs[i] = 0;
            sectionIndex = 0;
            Relayout();
            ShowSection(0);
            if (stage != null) stage.Snap();
            RefreshPresets();
            tween.In(new Vector2(0f, -18f));
            FocusDefault();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        public void FocusDefault()
        {
            UiCoreStyle.Select(sectionCards[sectionIndex].button);
        }

        protected override void OnClosed()
        {
            stagePicture.texture = null;
            stagePicture.color = Color.clear;
            if (stage != null) stage.Hide();
            if (portraits != null) Destroy(portraits.gameObject);
            portraits = null;
            for (int i = 0; i < cards.Count; i++) cards[i].Release();
            for (int i = 0; i < sectionCards.Length; i++) sectionCards[i].Release();
            for (int i = 0; i < presetCards.Length; i++) presetCards[i].Release();
            Sfx.Play(SfxId.UiClose, 0.45f);
        }

        protected override void OnDestroy()
        {
            if (stage != null) Destroy(stage.gameObject);
            if (portraits != null) Destroy(portraits.gameObject);
            base.OnDestroy();
        }

        void EnsureStage()
        {
            if (root == null || root.headless || root.previewPrefab == null) return;
            if (stage == null) stage = CharacterStage.Create(root.previewPrefab);
            if (portraits == null) portraits = CharacterPortraits.Create(root.previewPrefab);
        }

        void Update()
        {
            if (!isOpen) return;
            Relayout();
            PlaceFloor();
            if (thumbsStale) AskThumbs();
            if (iconTimer > 0f)
            {
                iconTimer -= Time.unscaledDeltaTime;
                if (iconTimer <= 0f) AskIcons();
            }
            bool asking = root.dialog != null && root.dialog.isOpen;
            if (GameInput.pausePressed && hasChanges && !asking && !wasAsking) AskToLeave();
            wasAsking = asking;
        }

        float PixelScale()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            return canvas != null ? Mathf.Max(0.2f, canvas.rootCanvas.scaleFactor) : 1f;
        }

        void Relayout()
        {
            Vector2 size = rect.rect.size;
            if (size == laidOut || size.x < 10f || size.y < 10f) return;
            laidOut = size;
            float height = size.y - headerHeight - footerHeight;
            UiCoreStyle.TopLeft(sectionList, margin, headerHeight, sectionWidth, height);
            float step = Mathf.Min(82f, (height + 7f) / sections.Length);
            for (int i = 0; i < sectionCards.Length; i++)
            {
                UiCoreStyle.TopLeft(sectionCards[i].rect, 0f, i * step, sectionWidth, step - 7f);
                sectionCards[i].ShapeRow(step - 7f);
            }
            float left = margin + sectionWidth + gap;
            UiCoreStyle.TopLeft(optionPanel, left, headerHeight, optionWidth, height);
            left += optionWidth + gap;
            float stageWidth = Mathf.Max(200f, size.x - left - presetWidth - margin - gap);
            UiCoreStyle.TopLeft(stageColumn, left, headerHeight, stageWidth, height);
            UiCoreStyle.TopLeft(presetList, size.x - margin - presetWidth, headerHeight, presetWidth, height);
            LayoutPresets(height);
            LayoutStage(stageWidth, height);
            for (int i = 0; i < cards.Count; i++) cards[i].Blank();
            if (tabButtons.Count > 0) ShowTab(openTabs[sectionIndex]);
            iconTimer = 0.05f;
        }

        void LayoutPresets(float height)
        {
            const float buttonHeight = 40f;
            float step = Mathf.Min(256f, (height - 30f) / presetCards.Length);
            float card = step - buttonHeight - 20f;
            float half = (presetWidth - 6f) * 0.5f;
            for (int i = 0; i < presetCards.Length; i++)
            {
                float top = 30f + i * step;
                UiCoreStyle.TopLeft(presetCards[i].rect, 0f, top, presetWidth, card);
                presetCards[i].ShapeTile(30f);
                UiCoreStyle.TopLeft((RectTransform)presetUse[i].transform, 0f, top + card + 5f, half - 8f, buttonHeight);
                UiCoreStyle.TopLeft((RectTransform)presetKeep[i].transform, half - 2f, top + card + 5f, half + 8f, buttonHeight);
            }
        }

        void LayoutStage(float width, float height)
        {
            UiKit.Stretch(stageArea, 0f, 0f, outfitHeight, viewHeight);
            float view = height - outfitHeight - viewHeight;
            float outfitWidth = Mathf.Min(width, 460f);
            outfitRow.Show(null, outfitNames, outfitWidth);
            UiKit.Place(outfitRow.rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(outfitWidth, 44f));
            UiKit.Place(viewBar, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(466f, 44f));
            viewBar.localScale = Vector3.one * Mathf.Min(1f, (width - 10f) / 466f);
            UiKit.Place(stageGlow, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, view * 0.02f), new Vector2(width * 1.03f, view * 1.12f));
            if (stage == null) return;
            float scale = PixelScale() * 1.5f;
            stage.Show(Mathf.RoundToInt(width * scale), Mathf.RoundToInt(view * scale));
            stagePicture.texture = stage.target;
            stagePicture.color = Color.white;
        }

        void PlaceFloor()
        {
            if (stage == null) return;
            Vector2 size = stageArea.rect.size;
            float meter = stage.feetScale * size.y;
            floorShadow.anchorMin = floorShadow.anchorMax = Vector2.zero;
            floorShadow.anchoredPosition = new Vector2(stage.feetPoint.x * size.x, stage.feetPoint.y * size.y);
            floorShadow.sizeDelta = new Vector2(meter * 1.15f, meter * 0.2f);
        }

        public void ShowSection(int index)
        {
            sectionIndex = Mathf.Clamp(index, 0, sections.Length - 1);
            for (int i = 0; i < sectionCards.Length; i++) sectionCards[i].SetChosen(i == sectionIndex);
            UiKit.SetActive(combineButton, sections[sectionIndex].isCosmetic);
            CatalogTab[] tabs = sections[sectionIndex].tabs;
            while (tabButtons.Count < tabs.Length)
            {
                int position = tabButtons.Count;
                Button button = UiCoreStyle.Button(tabStrip, "Tab", string.Empty, () => OpenTab(position), UiTheme.bodySize);
                CreatorStyle.FitText(UiCoreStyle.Caption(button), UiTheme.tinySize, UiTheme.bodySize);
                tabButtons.Add(button);
            }
            OpenTab(openTabs[sectionIndex]);
        }

        public void OpenTab(int index)
        {
            openTabs[sectionIndex] = Mathf.Clamp(index, 0, sections[sectionIndex].tabs.Length - 1);
            for (int i = 0; i < cards.Count; i++) cards[i].Blank();
            ShowTab(openTabs[sectionIndex]);
            cardScroll.StopMovement();
            ScrollTo(CardFor(profile[tab.main]), true);
            SetOutfit(tab.bare ? 0 : wantedOutfit);
            if (stage != null) stage.Focus(tab.focus);
        }

        void ShowTab(int index)
        {
            CatalogTab[] tabs = sections[sectionIndex].tabs;
            LayoutTabs(tabs, index);
            float inner = optionWidth - 28f;
            float below = LayoutColors(inner);
            float top = tabStrip.gameObject.activeSelf ? tabHeight + 24f : 14f;
            cardFrame.anchorMin = Vector2.zero;
            cardFrame.anchorMax = Vector2.one;
            cardFrame.offsetMin = new Vector2(14f, below > 0f ? below + 24f : 14f);
            cardFrame.offsetMax = new Vector2(-14f, -top);
            LayoutCards(inner - 20f);
            RefreshChoices();
            thumbsStale = true;
        }

        void LayoutTabs(CatalogTab[] tabs, int index)
        {
            bool several = tabs.Length > 1;
            UiKit.SetActive(tabStrip, several);
            if (!several) return;
            float inner = optionWidth - 28f;
            UiCoreStyle.TopLeft(tabStrip, 14f, 12f, inner, tabHeight);
            float total = 0f;
            var widths = new float[tabs.Length];
            for (int i = 0; i < tabs.Length; i++)
            {
                TextMeshProUGUI caption = UiCoreStyle.Caption(tabButtons[i]);
                UiCoreStyle.SetCaption(tabButtons[i], tabs[i].title);
                widths[i] = UiCoreStyle.Measure(caption, tabs[i].title).x + 30f;
                total += widths[i];
            }
            float spare = inner - (tabs.Length - 1) * 6f;
            float grow = tabs.Length > 3 ? Mathf.Max(0f, spare - total) / tabs.Length : Mathf.Clamp((spare - total) / tabs.Length, 0f, 70f);
            float shrink = Mathf.Min(1f, spare / total);
            float left = 0f;
            for (int i = 0; i < tabButtons.Count; i++)
            {
                UiKit.SetActive(tabButtons[i], i < tabs.Length);
                if (i >= tabs.Length) continue;
                float width = widths[i] * shrink + grow;
                UiCoreStyle.TopLeft((RectTransform)tabButtons[i].transform, left, 0f, width, tabHeight);
                CreatorStyle.Paint(tabButtons[i], i == index);
                left += width + 6f;
            }
        }

        float LayoutColors(float width)
        {
            CatalogTab open = tab;
            float top = 0f;
            for (int i = 0; i < open.colors.Length; i++)
            {
                if (colorRows.Count <= i) colorRows.Add(new CreatorColorRow(colorArea, Choose));
                if (i > 0) top += 8f;
                float height = colorRows[i].Show(open.colors[i], width, CharacterCatalog.Missing(open.colors[i], open, profile));
                UiCoreStyle.TopLeft(colorRows[i].rect, 0f, top, width, height);
                top += height;
            }
            for (int i = 0; i < colorRows.Count; i++) UiKit.SetActive(colorRows[i].rect, i < open.colors.Length);
            UiKit.SetActive(extraRow.rect, open.hasExtra);
            if (open.hasExtra)
            {
                TraitOptions options = CharacterTraits.Of(open.extra);
                var names = new string[options.count];
                for (int i = 0; i < names.Length; i++) names[i] = options.names[options.OptionAt(i)];
                if (top > 0f) top += 8f;
                float height = extraRow.Show(options.title, names, width);
                UiCoreStyle.TopLeft(extraRow.rect, 0f, top, width, height);
                top += height + 4f;
            }
            colorArea.anchorMin = Vector2.zero;
            colorArea.anchorMax = Vector2.zero;
            colorArea.pivot = Vector2.zero;
            colorArea.anchoredPosition = new Vector2(14f, 12f);
            colorArea.sizeDelta = new Vector2(width, top);
            return top;
        }

        void LayoutCards(float width)
        {
            CatalogTab open = tab;
            TraitOptions options = CharacterTraits.Of(open.main);
            shownCards = options.count;
            while (cards.Count < shownCards)
            {
                CreatorCard card = CreatorCard.Create(cardList, "Card", false, UiTheme.smallSize);
                card.button.onClick.AddListener(() => Choose(tab.main, card.option));
                card.reached += reached => ScrollTo(reached, false);
                cards.Add(card);
            }
            int columns = open.columns > 0 ? open.columns : Mathf.Max(1, Mathf.FloorToInt((width + cardGap) / (cardWidth + cardGap)));
            float side = (width - cardGap * (columns - 1)) / columns;
            float tall = open.tall ? side * 1.62f + captionHeight : side * 0.94f + captionHeight;
            for (int i = 0; i < cards.Count; i++)
            {
                CreatorCard card = cards[i];
                UiKit.SetActive(card, i < shownCards);
                if (i >= shownCards) continue;
                int option = options.OptionAt(i);
                card.Bind(option, options.names[option]);
                UiCoreStyle.TopLeft(card.rect, 6f + i % columns * (side + cardGap), 6f + i / columns * (tall + cardGap), side, tall);
                card.ShapeTile(captionHeight);
            }
            int rows = (shownCards + columns - 1) / columns;
            cardList.sizeDelta = new Vector2(0f, rows * (tall + cardGap) - cardGap + 12f);
        }

        public CreatorCard CardFor(int option)
        {
            for (int i = 0; i < shownCards; i++)
            {
                if (cards[i].option == option) return cards[i];
            }
            return null;
        }

        public CreatorSwatch SwatchFor(Trait trait, int option)
        {
            for (int i = 0; i < tab.colors.Length; i++)
            {
                if (tab.colors[i] == trait) return colorRows[i].SwatchFor(option);
            }
            return null;
        }

        public Button ExtraButton(int position) => tab.hasExtra ? extraRow.ButtonAt(position) : null;

        public Button TabButton(int position) => position < sections[sectionIndex].tabs.Length ? tabButtons[position] : null;

        public CreatorCard SectionCard(int position) => sectionCards[position];

        void ScrollTo(CreatorCard card, bool center)
        {
            if (card == null) return;
            Canvas.ForceUpdateCanvases();
            float view = cardScroll.viewport.rect.height;
            float length = cardList.rect.height;
            if (length <= view)
            {
                cardList.anchoredPosition = Vector2.zero;
                return;
            }
            float top = -card.rect.anchoredPosition.y;
            float height = card.rect.rect.height;
            float at = cardList.anchoredPosition.y;
            if (center) at = top < view * 0.6f ? 0f : top + height * 0.5f - view * 0.5f;
            else if (top - cardGap < at) at = top - cardGap;
            else if (top + height + cardGap > at + view) at = top + height + cardGap - view;
            cardList.anchoredPosition = new Vector2(0f, Mathf.Clamp(at, 0f, length - view));
        }

        void Change(CharacterProfile next)
        {
            next = next.Sanitized();
            if (next.Equals(profile)) return;
            past.Add(profile);
            if (past.Count > longestPast) past.RemoveAt(0);
            Adopt(next);
        }

        void Adopt(CharacterProfile next)
        {
            profile = next;
            LayoutBelow();
            RefreshChoices();
            thumbsStale = true;
            iconTimer = iconDelay;
        }

        void LayoutBelow()
        {
            for (int i = 0; i < tab.colors.Length; i++) colorRows[i].Show(tab.colors[i], optionWidth - 28f, CharacterCatalog.Missing(tab.colors[i], tab, profile));
        }

        void RefreshCosmetic(CatalogTab open)
        {
            CharacterCatalog.TrySlot(open.main, out CosmeticSlot slot);
            int picked = profile[open.main];
            TraitOptions options = CharacterTraits.Of(open.main);
            CreatorCard card = picked > 0 ? CardFor(picked) : null;
            for (int i = 0; i < shownCards; i++) cards[i].Bind(cards[i].option, options.names[cards[i].option]);
            if (card != null && Cosmetics.IsOff(profile, slot)) card.Bind(picked, options.names[picked] + " (desligado)");
            if (open.hasExtra) extraRow.Allow(picked > 0, picked > 0 ? "Efeito especial" : "Efeito especial: escolha um acessório primeiro");
        }

        void RefreshChoices()
        {
            CatalogTab open = tab;
            for (int i = 0; i < shownCards; i++) cards[i].SetChosen(cards[i].option == profile[open.main]);
            for (int i = 0; i < open.colors.Length; i++) colorRows[i].Refresh(profile);
            if (open.hasExtra)
            {
                TraitOptions options = CharacterTraits.Of(open.extra);
                for (int i = 0; i < options.count; i++)
                {
                    if (options.OptionAt(i) == profile[open.extra]) extraRow.SetChosen(i);
                }
            }
            if (open.hasExtra && !open.isCosmetic) extraRow.Allow(true, CharacterTraits.Of(open.extra).title);
            if (open.isCosmetic) RefreshCosmetic(open);
            undoButton.interactable = past.Count > 0;
            if (stage != null) stage.Apply(CharacterCatalog.OnStage(open, profile));
        }

        public void Choose(Trait trait, int option)
        {
            CharacterProfile next = profile;
            next[trait] = (byte)option;
            if (trait == Trait.Silhouette) next = CharacterSilhouette.Suited(next, profile[Trait.Silhouette]);
            if (CharacterCatalog.TrySlot(trait, out CosmeticSlot slot)) next = Cosmetics.Switched(next, slot, true);
            Change(next);
            if (trait == Trait.Voice) Sfx.Play(SfxId.PlayerHurt, 0.75f, CharacterTraits.VoicePitch(option));
            if (trait == Trait.Pose && stage != null && stage.model != null) stage.model.ShowIdle();
        }

        void PickExtra(int position)
        {
            Choose(tab.extra, CharacterTraits.Of(tab.extra).OptionAt(position));
        }

        void PickOutfit(int outfit)
        {
            wantedOutfit = outfit;
            SetOutfit(outfit);
        }

        void SetOutfit(int outfit)
        {
            outfitRow.SetChosen(outfit);
            if (shownOutfit == outfit) return;
            shownOutfit = outfit;
            if (stage != null) stage.Wear(outfit == 0 ? null : outfit == 1 ? casualOutfit : armedOutfit);
        }

        void DragStage(Vector2 delta)
        {
            if (stage != null) stage.Drag(delta / PixelScale());
        }

        void ZoomStage(float steps)
        {
            if (stage != null) stage.Zoom(steps);
        }

        void TurnStage(float degrees)
        {
            if (stage != null) stage.Turn(degrees);
        }

        void LookAt(PortraitFrame frame)
        {
            if (stage != null) stage.Focus(frame);
        }

        static char ValidateNameCharacter(string text, int index, char added)
        {
            if (char.IsLetterOrDigit(added) || added == ' ' || added == '_' || added == '-' || added == '.') return added;
            return '\0';
        }

        public void Randomize()
        {
            Change(CharacterCatalog.KeepCosmetics(profile, CharacterProfile.RandomStyle(random)));
        }

        public void Combine()
        {
            Change(CharacterCatalog.Combine(profile, random));
            LookAt(CharacterCatalog.wholeBody);
        }

        public void Undo()
        {
            if (past.Count == 0) return;
            CharacterProfile last = past[past.Count - 1];
            past.RemoveAt(past.Count - 1);
            Adopt(last);
        }

        void RefreshPresets()
        {
            for (int i = 0; i < presetCards.Length; i++) RefreshPreset(i);
        }

        void RefreshPreset(int slot)
        {
            CreatorCard card = presetCards[slot];
            bool filled = GameSettings.TryGetLookPreset(slot, out CharacterProfile saved);
            card.Bind(slot, filled ? "Modelo " + (slot + 1) : "Vazio");
            card.SetEmpty(!filled);
            presetUse[slot].interactable = filled;
            card.Blank();
            if (filled) Ask(card, Still(saved), presetFrame, false);
        }

        void PressPreset(int slot)
        {
            if (GameSettings.TryGetLookPreset(slot, out _)) UsePreset(slot);
            else KeepPreset(slot);
        }

        public void UsePreset(int slot)
        {
            if (GameSettings.TryGetLookPreset(slot, out CharacterProfile saved)) Change(saved);
        }

        public void KeepPreset(int slot)
        {
            if (GameSettings.TryGetLookPreset(slot, out CharacterProfile saved) && !saved.Equals(profile))
            {
                root.Confirm("Trocar modelo", "O modelo " + (slot + 1) + " já tem um personagem guardado. Colocar o atual no lugar dele?", "Trocar", () => StorePreset(slot));
                return;
            }
            StorePreset(slot);
        }

        void StorePreset(int slot)
        {
            GameSettings.SetLookPreset(slot, profile);
            GameSettings.Save();
            RefreshPreset(slot);
        }

        static CharacterProfile Still(CharacterProfile value)
        {
            value[Trait.Pose] = 0;
            return value;
        }

        void Ask(CreatorCard card, CharacterProfile shown, PortraitFrame frame, bool posed, bool clothed = false)
        {
            if (portraits == null) return;
            var request = new CharacterPortraits.Request { profile = shown, frame = frame, target = card.Target(PixelScale() * 2f), posed = posed, dress = !clothed ? undress : tab.shortLegs ? dressSummer : dressCasual, finished = card.Reveal };
            card.Await(request);
            portraits.Ask(request);
        }

        void AskThumbs()
        {
            thumbsStale = false;
            CatalogTab open = tab;
            CharacterProfile key = CharacterCatalog.Clear(open, profile);
            key[open.main] = 0;
            if (open.hasExtra && open.extra == Trait.Voice) key[Trait.Voice] = 0;
            bool same = key.Equals(thumbKey);
            thumbKey = key;
            int first = 0;
            while (first < shownCards - 1 && -cards[first].rect.anchoredPosition.y + cards[first].rect.rect.height < cardList.anchoredPosition.y) first++;
            for (int k = 0; k < shownCards; k++)
            {
                CreatorCard card = cards[(first + k) % shownCards];
                if (same && (card.hasPicture || card.isWaiting)) continue;
                CharacterProfile shown = key;
                shown[open.main] = (byte)card.option;
                Ask(card, shown, CharacterCatalog.ThumbFor(open, card.option), open.posed, open.isCosmetic);
            }
        }

        void AskIcons()
        {
            if (portraits == null) return;
            var frames = new PortraitFrame[sectionCards.Length];
            var targets = new RenderTexture[sectionCards.Length];
            for (int i = 0; i < sectionCards.Length; i++)
            {
                frames[i] = sections[i].icon;
                targets[i] = sections[i].isCosmetic ? null : sectionCards[i].Target(PixelScale() * 2f);
            }
            var request = new CharacterPortraits.Request { profile = CharacterCatalog.Plain(Still(profile)), frames = frames, targets = targets, dress = undress, finished = RevealIcons };
            for (int i = 0; i < sectionCards.Length; i++) if (!sections[i].isCosmetic) sectionCards[i].Await(request);
            portraits.Ask(request);
            for (int i = 0; i < sections.Length; i++) if (sections[i].isCosmetic) Ask(sectionCards[i], CharacterCatalog.Showcase(Still(profile)), sections[i].icon, false, true);
        }

        void RevealIcons(CharacterPortraits.Request done)
        {
            for (int i = 0; i < sectionCards.Length; i++) if (!sections[i].isCosmetic) sectionCards[i].Reveal(done);
        }

        void Leave()
        {
            if (hasChanges) AskToLeave();
            else Close();
        }

        void AskToLeave()
        {
            root.Confirm("Sair sem salvar?", "As mudanças do seu personagem serão perdidas.", "Sair sem salvar", Close);
        }

        public void Save()
        {
            string typed = nameField.text != null ? nameField.text.Trim() : string.Empty;
            GameSettings.playerName = typed;
            GameSettings.profile = profile;
            GameSettings.Save();
            GameEvents.Notify("Personagem salvo! Você é " + GameSettings.playerName + ".", UiTheme.good);
            if (root != null && root.mainMenu != null) root.mainMenu.RefreshProfile();
            Close();
        }
    }
}
