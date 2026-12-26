using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class MapScreen
    {
        const string lastIconKey = "Ilhado.MapMark.Icon";
        const string lastColorKey = "Ilhado.MapMark.Color";
        const string lastShareKey = "Ilhado.MapMark.Share";
        const float panelWidth = 396f;
        const float panelPad = 14f;
        const float panelInner = panelWidth - panelPad * 2f;
        const float panelTall = 334f;
        const float panelShort = 146f;
        const float panelHeader = 42f;

        RectTransform panel;
        UiCoreTween panelTween;
        TextMeshProUGUI panelTitle;
        TextMeshProUGUI panelInfo;
        RectTransform panelForm;
        TMP_InputField panelName;
        TextMeshProUGUI panelHint;
        Button[] iconButtons;
        Image[] iconFrames;
        Button[] colorButtons;
        Image[] colorFrames;
        Button shareButton;
        UiSwitch shareSwitch;
        Button panelMain;
        Button panelFollow;
        Button panelRemove;
        MarkMarker draft;
        bool panelOpen;
        bool isDraft;
        bool draftFollow;
        int editedId;
        int editIcon;
        int editColor;
        bool editShared;
        string shownInfo;
        int infoMeters = -1;

        public bool isMarkPanelOpen => panelOpen;

        void BuildPanel()
        {
            panel = UiCoreStyle.Frame(viewport, "PainelMarcacao", new Vector2(panelWidth, panelTall));
            var corner = new Vector2(0f, 1f);
            UiKit.Place(panel, corner, corner, Vector2.zero, new Vector2(panelWidth, panelTall));
            panelTween = UiCoreTween.Attach(panel);
            panelTitle = UiCoreStyle.Header(panel, "Marcação", panelHeader, UiTheme.bodySize);
            panelTitle.richText = false;
            UiKit.Stretch(panelTitle.rectTransform, panelPad, 48f, 0f, 2f);
            Button close = UiCoreStyle.CloseButton((RectTransform)panelTitle.transform.parent, () => ClosePanel(false));
            ((RectTransform)close.transform).sizeDelta = new Vector2(36f, 36f);
            panelForm = UiKit.CreateRect("Campos", panel);
            UiKit.Stretch(panelForm);
            float y = panelHeader + 14f;
            panelName = UiKit.InputField(panelForm, "Nome", MarkStyle.IconName(0), UiTheme.bodySize);
            panelName.lineType = TMP_InputField.LineType.SingleLine;
            panelName.richText = false;
            panelName.characterLimit = MapMarks.nameLength;
            panelName.restoreOriginalTextOnEscape = false;
            panelName.onValidateInput = (text, index, added) => char.IsControl(added) || added == '<' || added == '>' ? '\0' : added;
            panelName.onValueChanged.AddListener(_ => RefreshEdited());
            panelName.onSubmit.AddListener(_ => ClosePanel(true));
            panelHint = (TextMeshProUGUI)panelName.placeholder;
            UiCoreStyle.TopLeft((RectTransform)panelName.transform, panelPad, y, panelInner, 42f);
            y += 42f + 10f;
            int count = MarkStyle.iconCount;
            const float cell = 41f;
            float step = (panelInner - cell) / (count - 1);
            iconButtons = new Button[count];
            iconFrames = new Image[count];
            for (int i = 0; i < count; i++)
            {
                int index = i;
                Button button = UiCoreStyle.IconButton(panelForm, "Icone" + i, UiIcon.Flag, () => ChooseIcon(index), 25f);
                button.GetComponent<MenuButtonFx>().icon.GetComponent<Image>().sprite = MarkStyle.Icon(i);
                UiCoreStyle.Paint(button, UiTheme.slot, UiTheme.slotHover);
                UiCoreStyle.TopLeft((RectTransform)button.transform, panelPad + i * step, y, cell, cell);
                iconButtons[i] = button;
                iconFrames[i] = InventoryUi.Frame(button.transform, UiTheme.accent, 2f);
            }
            y += cell + 8f;
            count = MarkStyle.colorCount;
            colorButtons = new Button[count];
            colorFrames = new Image[count];
            for (int i = 0; i < count; i++)
            {
                int index = i;
                Button button = UiCoreStyle.Button(panelForm, "Cor" + i, string.Empty, () => ChooseColor(index));
                button.GetComponent<MenuButtonFx>().accentWidth = 0f;
                UiCoreStyle.Paint(button, UiTheme.slot, UiTheme.slotHover);
                UiCoreStyle.TopLeft((RectTransform)button.transform, panelPad + i * step, y, cell, 34f);
                Image dot = UiKit.Panel(button.transform, "Tinta", MarkStyle.ColorOf(i), false);
                dot.sprite = UiCoreStyle.circleSprite;
                var middle = new Vector2(0.5f, 0.5f);
                UiKit.Place(dot.rectTransform, middle, middle, Vector2.zero, new Vector2(20f, 20f));
                colorButtons[i] = button;
                colorFrames[i] = InventoryUi.Frame(button.transform, UiTheme.accent, 2f);
            }
            y += 34f + 10f;
            shareButton = UiCoreStyle.Button(panelForm, "Grupo", "Mostrar para o grupo", ToggleShare, UiTheme.smallSize);
            UiCoreStyle.Paint(shareButton, UiTheme.row, UiTheme.rowHover);
            TextMeshProUGUI share = UiCoreStyle.Line(UiCoreStyle.Caption(shareButton));
            share.alignment = TextAlignmentOptions.Left;
            UiKit.Stretch(share.rectTransform, 42f, 66f, 0f, 0f);
            Image people = UiKit.Icon(shareButton.transform, "Pessoas", UiIcons.Get(UiIcon.Share));
            people.color = UiTheme.textSoft;
            UiKit.Place(people.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(11f, 0f), new Vector2(22f, 22f));
            shareSwitch = UiSwitch.Create(shareButton.transform);
            UiCoreStyle.TopLeft((RectTransform)shareButton.transform, panelPad, y, panelInner, 38f);
            panelInfo = UiCoreStyle.Line(UiKit.Label(panel, "Onde", string.Empty, UiTheme.smallSize, UiTheme.textDim));
            UiKit.Place(panelInfo.rectTransform, Vector2.zero, Vector2.zero, new Vector2(panelPad + 1f, panelPad + 40f + 7f), new Vector2(panelInner, 22f));
            panelMain = UiCoreStyle.AccentButton(panel, "Salvar", "Salvar", () => ClosePanel(true), UiTheme.smallSize);
            panelFollow = UiCoreStyle.Button(panel, "Seguir", "Seguir", FollowEdited, UiTheme.smallSize);
            panelRemove = UiCoreStyle.Button(panel, "Apagar", "Apagar", RemoveEdited, UiTheme.smallSize);
            FootButton(panelMain, 0f, 148f);
            FootButton(panelFollow, 154f, 104f);
            FootButton(panelRemove, 264f, 104f);
            draft = CreateMarkMarker();
            panel.gameObject.SetActive(false);
        }

        static void FootButton(Button button, float x, float width) => UiKit.Place((RectTransform)button.transform, Vector2.zero, Vector2.zero, new Vector2(panelPad + x, panelPad), new Vector2(width, 40f));

        void BeginDraft(Vector3 position)
        {
            MapMarks marks = MapMarks.instance;
            if (marks == null) return;
            if (marks.CountMine() >= MapMarks.limit)
            {
                GameEvents.Notify("Você já tem " + MapMarks.limit + " marcações. Apague uma para criar outra.", UiTheme.bad);
                Sfx.Play(SfxId.UiError, 0.6f);
                return;
            }
            isDraft = true;
            draftFollow = false;
            editedId = 0;
            draft.marker.world = position;
            draft.marker.halo.enabled = true;
            draft.marker.halo.color = UiTheme.accent;
            ShowPanel(string.Empty, Prefs.GetInt(lastIconKey), Prefs.GetInt(lastColorKey), Prefs.GetInt(lastShareKey, 1) == 1, true);
            Sfx.Play(SfxId.UiMove, 0.6f, 1.15f);
        }

        void OpenPanel(MapMarks.View view)
        {
            isDraft = false;
            draftFollow = false;
            editedId = view.id;
            ShowPanel(view.name, view.data.icon, view.data.color, view.data.shared, view.mine);
        }

        void ShowPanel(string title, int icon, int color, bool shared, bool editable)
        {
            panelOpen = true;
            editIcon = Mathf.Clamp(icon, 0, MarkStyle.iconCount - 1);
            editColor = Mathf.Clamp(color, 0, MarkStyle.colorCount - 1);
            editShared = shared;
            infoMeters = -1;
            shownInfo = null;
            MapMarks.View view = isDraft ? null : MapMarks.instance.Find(editedId);
            panelTitle.text = isDraft ? "Nova marcação" : editable ? "Sua marcação" : view.title;
            panelForm.gameObject.SetActive(editable);
            panel.sizeDelta = new Vector2(panelWidth, editable ? panelTall : panelShort);
            FootButton(panelMain, 0f, editable ? 148f : 181f);
            FootButton(panelFollow, editable ? 154f : 187f, editable ? 104f : 181f);
            UiCoreStyle.SetCaption(panelMain, editable ? "Salvar" : "Fechar");
            UiCoreStyle.SetCaption(panelRemove, isDraft ? "Cancelar" : "Apagar");
            panelRemove.GetComponent<MenuButtonFx>().SetColor(isDraft ? UiTheme.text : UiTheme.bad);
            UiKit.SetActive(panelRemove, editable);
            bool grouped = GroupManager.isCoop || Game.localPlayer != null && Game.localPlayer.groupId.Value != 0;
            UiCoreStyle.SetCaption(shareButton, grouped ? "Mostrar para o grupo" : "Mostrar para o grupo (sem grupo)");
            panelName.SetTextWithoutNotify(title);
            RefreshEdited();
            panel.SetAsLastSibling();
            PlacePanel(Game.terrain);
            panelTween.In(new Vector2(0f, -10f));
            if (GameInput.usingPad || !editable) UiCoreStyle.Select(panelMain);
            else
            {
                UiCoreStyle.Select(panelName);
                panelName.ActivateInputField();
            }
        }

        string EditedTitle()
        {
            string typed = panelName.text.Trim();
            return typed.Length > 0 ? typed : MarkStyle.IconName(editIcon);
        }

        void RefreshEdited()
        {
            if (!panelOpen) return;
            panelHint.text = MarkStyle.IconName(editIcon);
            Color color = MarkStyle.ColorOf(editColor);
            for (int i = 0; i < iconButtons.Length; i++)
            {
                iconFrames[i].enabled = i == editIcon;
                iconButtons[i].GetComponent<MenuButtonFx>().SetColor(i == editIcon ? color : UiTheme.textDim);
            }
            for (int i = 0; i < colorButtons.Length; i++) colorFrames[i].enabled = i == editColor;
            shareSwitch.Set(editShared);
            bool followed = isDraft ? draftFollow : MapMarks.instance != null && MapMarks.instance.followedId == editedId;
            UiCoreStyle.SetCaption(panelFollow, followed ? "Seguindo" : "Seguir");
            panelFollow.GetComponent<MenuButtonFx>().SetColor(followed ? UiTheme.accent : UiTheme.text);
            if (isDraft)
            {
                draft.pin.Set(editIcon, color);
                SetMarkerLabel(draft.marker, EditedTitle());
            }
            markDirty = true;
        }

        public void ChooseIcon(int index)
        {
            editIcon = index;
            RefreshEdited();
        }

        public void ChooseColor(int index)
        {
            editColor = index;
            RefreshEdited();
        }

        void ToggleShare()
        {
            editShared = !editShared;
            RefreshEdited();
        }

        void FollowEdited()
        {
            if (isDraft) draftFollow = !draftFollow;
            else if (MapMarks.instance != null) MapMarks.instance.Follow(editedId);
            RefreshEdited();
        }

        void RemoveEdited()
        {
            if (!isDraft && MapMarks.instance != null) MapMarks.instance.Remove(editedId);
            ClosePanel(false);
        }

        void ClosePanel(bool keep)
        {
            if (!panelOpen) return;
            MapMarks marks = MapMarks.instance;
            string title = panelName.text.Trim();
            if (keep && marks != null)
            {
                if (isDraft) marks.Place(draft.marker.world, title, editIcon, editColor, editShared, draftFollow);
                else
                {
                    MapMarks.View view = marks.Find(editedId);
                    if (view != null && view.mine && (view.name != title || view.data.icon != editIcon || view.data.color != editColor || view.data.shared != editShared)) marks.Edit(editedId, title, editIcon, editColor, editShared);
                }
                if (panelForm.gameObject.activeSelf)
                {
                    Prefs.SetInt(lastIconKey, editIcon);
                    Prefs.SetInt(lastColorKey, editColor);
                    Prefs.SetInt(lastShareKey, editShared ? 1 : 0);
                }
            }
            panelOpen = false;
            isDraft = false;
            editedId = 0;
            markDirty = true;
            Hide(draft.marker);
            if (panelName.isFocused) panelName.DeactivateInputField();
            UiCoreStyle.ClearSelection();
            if (isOpen) panelTween.Out(new Vector2(0f, -8f), true);
            else panel.gameObject.SetActive(false);
            if (isOpen && GameInput.usingPad) UiCoreStyle.Select(markHere);
        }

        void CheckPanel(MapMarks marks)
        {
            if (panelOpen && (marks == null || !isDraft && marks.Find(editedId) == null)) ClosePanel(false);
        }

        void UpdatePanel(TerrainGenerator terrain, float time)
        {
            if (!panelOpen) return;
            if (GameInput.pausePressed)
            {
                ClosePanel(false);
                return;
            }
            if (isDraft) PlaceMark(draft, terrain, time);
            PlacePanel(terrain);
        }

        void PlacePanel(TerrainGenerator terrain)
        {
            Vector3 world = draft.marker.world;
            if (!isDraft)
            {
                MapMarks.View view = MapMarks.instance.Find(editedId);
                if (view == null) return;
                world = view.position;
            }
            Vector2 map01 = terrain.WorldToMap01(world);
            Vector2 local = (map01 - center) * (viewSize * zoom);
            Rect bounds = viewport.rect;
            Vector2 at = local + bounds.center;
            float x = at.x + 34f;
            if (x + panelWidth > bounds.xMax - 10f) x = at.x - 34f - panelWidth;
            float y = Mathf.Clamp(at.y + 70f, bounds.yMin + panel.sizeDelta.y + 64f, bounds.yMax - 10f);
            panelTween.SetHome(new Vector2(Mathf.Clamp(x, bounds.xMin + 10f, bounds.xMax - panelWidth - 10f), y));
            int meters = Game.localPlayer != null ? FlatMeters(Game.localPlayer.transform.position, world) : 0;
            if (meters == infoMeters && shownInfo != null) return;
            infoMeters = meters;
            int column = Mathf.Clamp(Mathf.FloorToInt(map01.x * gridDivisions), 0, gridDivisions - 1);
            int row = Mathf.Clamp(Mathf.FloorToInt((1f - map01.y) * gridDivisions), 0, gridDivisions - 1);
            MapMarks.View shown = isDraft ? null : MapMarks.instance.Find(editedId);
            shownInfo = (char)('A' + column) + (row + 1).ToString() + "   ·   " + meters + " m daqui" + (shown != null && !shown.mine ? "   ·   de " + shown.owner : string.Empty);
            panelInfo.text = shownInfo;
        }

        bool OverPanel(Vector2 screenPosition) => panelOpen && RectTransformUtility.RectangleContainsScreenPoint(panel, screenPosition, eventCamera);
    }
}
