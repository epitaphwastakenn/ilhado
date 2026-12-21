using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class CharacterCreator : UiScreen, IMenuFocus
    {
        public float windowWidth = 1240f;
        public float windowHeight = 820f;
        public float columnWidth = 600f;
        public float rowSpacing = 54f;
        public string starterShirt = "camiseta";
        public string starterPants = "calca_jeans";

        enum Trait
        {
            Skin,
            HairStyle,
            HairColor,
            Eyes,
            Beard,
            Face
        }

        RectTransform window;
        UiCoreTween tween;
        TMP_InputField nameField;
        MenuSelector[] selectors;
        RawImage previewImage;
        TextMeshProUGUI previewHint;
        MenuPreview preview;
        Button saveButton;
        CharacterProfile profile;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, new Color(0f, 0f, 0f, 0.55f));
            window = UiCoreStyle.Window(rect, "Window", "PERSONAGEM", new Vector2(windowWidth, windowHeight), out RectTransform body, out TextMeshProUGUI title);
            title.characterSpacing = 4f;
            nameField = MenuWidgets.Field(body, "Nome", "Sobrevivente", Vector2.zero, columnWidth);
            nameField.characterLimit = 20;
            nameField.onValidateInput = ValidateNameCharacter;
            UiCoreStyle.Section(body, "LookSection", "Aparência", 62f, columnWidth);
            selectors = new MenuSelector[6];
            selectors[(int)Trait.Skin] = MenuWidgets.Selector(body, "Tom de pele", new Vector2(0f, 96f), columnWidth, step => Step(Trait.Skin, step));
            selectors[(int)Trait.HairStyle] = MenuWidgets.Selector(body, "Cabelo", new Vector2(0f, 96f + rowSpacing), columnWidth, step => Step(Trait.HairStyle, step));
            selectors[(int)Trait.HairColor] = MenuWidgets.Selector(body, "Cor do cabelo", new Vector2(0f, 96f + rowSpacing * 2f), columnWidth, step => Step(Trait.HairColor, step));
            selectors[(int)Trait.Eyes] = MenuWidgets.Selector(body, "Cor dos olhos", new Vector2(0f, 96f + rowSpacing * 3f), columnWidth, step => Step(Trait.Eyes, step));
            selectors[(int)Trait.Beard] = MenuWidgets.Selector(body, "Barba", new Vector2(0f, 96f + rowSpacing * 4f), columnWidth, step => Step(Trait.Beard, step));
            selectors[(int)Trait.Face] = MenuWidgets.Selector(body, "Rosto", new Vector2(0f, 96f + rowSpacing * 5f), columnWidth, step => Step(Trait.Face, step));
            TextMeshProUGUI tip = UiKit.Label(body, "Tip", "Seu nome aparece para os outros jogadores. Você começa a partida sem roupas: a prévia mostra uma roupa inicial só para você ver o visual.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            UiCoreStyle.TopLeft(tip.rectTransform, 0f, 96f + rowSpacing * 6f + 8f, columnWidth, 70f);
            Button randomButton = UiCoreStyle.Button(body, "Random", "Aleatório", Randomize);
            UiKit.Place((RectTransform)randomButton.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(180f, 54f));
            Button backButton = UiCoreStyle.Button(body, "Back", "Voltar", Close);
            UiKit.Place((RectTransform)backButton.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(192f, 0f), new Vector2(170f, 54f));
            saveButton = UiCoreStyle.AccentButton(body, "Save", "Salvar", Save, UiTheme.bodySize + 2f);
            UiKit.Place((RectTransform)saveButton.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(columnWidth - 220f, 0f), new Vector2(220f, 54f));
            BuildPreview(body);
            tween = UiCoreTween.Attach(window, 0.14f);
        }

        void BuildPreview(RectTransform body)
        {
            Image frame = UiKit.Panel(body, "PreviewFrame", new Color(0.05f, 0.06f, 0.07f, 0.9f));
            RectTransform frameRect = frame.rectTransform;
            frameRect.anchorMin = new Vector2(0f, 0f);
            frameRect.anchorMax = new Vector2(1f, 1f);
            frameRect.pivot = new Vector2(0.5f, 0.5f);
            frameRect.offsetMin = new Vector2(columnWidth + 30f, 0f);
            frameRect.offsetMax = Vector2.zero;
            UiKit.Outline(frameRect, UiTheme.border);
            Image edge = UiKit.Panel(frameRect, "Edge", new Color(0f, 0f, 0f, 0.55f), false);
            edge.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(edge.rectTransform);
            RectTransform imageRect = UiKit.CreateRect("Preview", frameRect);
            UiKit.Stretch(imageRect, 6f, 6f, 6f, 6f);
            previewImage = imageRect.gameObject.AddComponent<RawImage>();
            previewImage.raycastTarget = true;
            previewImage.color = Color.white;
            var aspect = imageRect.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            aspect.aspectRatio = 560f / 760f;
            MenuDragArea drag = imageRect.gameObject.AddComponent<MenuDragArea>();
            drag.dragged += OnPreviewDragged;
            previewHint = UiCoreStyle.Line(UiCoreStyle.Text(frameRect, "Hint", "Arraste para girar", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Bottom));
            UiKit.Place(previewHint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(400f, 26f));
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            profile = GameSettings.profile.Sanitized();
            nameField.text = GameSettings.playerName;
            EnsurePreview();
            if (preview != null)
            {
                preview.Activate();
                preview.Dress(EquipSlot.Shirt, starterShirt);
                preview.Dress(EquipSlot.Pants, starterPants);
            }
            bool hasPreview = preview != null && preview.target != null && preview.hasModel;
            previewImage.texture = hasPreview ? preview.target : null;
            previewImage.color = hasPreview ? Color.white : new Color(1f, 1f, 1f, 0f);
            previewHint.text = hasPreview ? "Arraste para girar" : "Prévia indisponível";
            RefreshAll();
            tween.In(new Vector2(0f, -18f));
            FocusDefault();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        public void FocusDefault()
        {
            UiCoreStyle.Select(saveButton);
        }

        protected override void OnClosed()
        {
            if (preview != null) preview.Deactivate();
            previewImage.texture = null;
            Sfx.Play(SfxId.UiClose, 0.45f);
        }

        protected override void OnDestroy()
        {
            if (preview != null) Destroy(preview.gameObject);
            base.OnDestroy();
        }

        void EnsurePreview()
        {
            if (preview != null || root == null || root.headless || root.previewPrefab == null) return;
            preview = MenuPreview.Create(root.previewPrefab, null);
        }

        void OnPreviewDragged(float deltaX)
        {
            if (preview != null) preview.Drag(deltaX);
        }

        static char ValidateNameCharacter(string text, int index, char added)
        {
            if (char.IsLetterOrDigit(added) || added == ' ' || added == '_' || added == '-' || added == '.') return added;
            return '\0';
        }

        void Step(Trait trait, int step)
        {
            switch (trait)
            {
                case Trait.Skin:
                    profile.skinTone = Wrap(profile.skinTone, step, CharacterProfile.skinTones.Length);
                    break;
                case Trait.HairStyle:
                    profile.hairStyle = Wrap(profile.hairStyle, step, CharacterProfile.hairStyleNames.Length);
                    break;
                case Trait.HairColor:
                    profile.hairColor = Wrap(profile.hairColor, step, CharacterProfile.hairColors.Length);
                    break;
                case Trait.Eyes:
                    profile.eyeColor = Wrap(profile.eyeColor, step, CharacterProfile.eyeColors.Length);
                    break;
                case Trait.Beard:
                    profile.beard = Wrap(profile.beard, step, CharacterProfile.beardNames.Length);
                    break;
                default:
                    profile.face = Wrap(profile.face, step, CharacterProfile.faceNames.Length);
                    break;
            }
            RefreshAll();
        }

        static byte Wrap(byte value, int step, int count)
        {
            if (count <= 0) return 0;
            return (byte)(((value + step) % count + count) % count);
        }

        void Randomize()
        {
            profile = CharacterProfile.Random(new System.Random());
            RefreshAll();
        }

        void RefreshAll()
        {
            profile = profile.Sanitized();
            selectors[(int)Trait.Skin].SetValue(CharacterProfile.skinToneNames[profile.skinTone], profile.skin);
            selectors[(int)Trait.HairStyle].SetValue(CharacterProfile.hairStyleNames[profile.hairStyle]);
            selectors[(int)Trait.HairColor].SetValue(CharacterProfile.hairColorNames[profile.hairColor], profile.hair);
            selectors[(int)Trait.Eyes].SetValue(CharacterProfile.eyeColorNames[profile.eyeColor], profile.eyes);
            selectors[(int)Trait.Beard].SetValue(CharacterProfile.beardNames[profile.beard]);
            selectors[(int)Trait.Face].SetValue(CharacterProfile.faceNames[profile.face]);
            if (preview != null) preview.Apply(profile);
        }

        void Save()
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
