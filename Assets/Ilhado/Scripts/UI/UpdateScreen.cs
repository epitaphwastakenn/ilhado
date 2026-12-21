using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class UpdateScreenHost : MonoBehaviour
    {
        const int canvasOrder = 60;

        UpdateManager manager;
        UpdateScreen screen;

        void Start()
        {
            manager = GetComponent<UpdateManager>();
            if (Game.ui == null || Game.ui.headless) return;
            Canvas canvas = UiKit.CreateCanvas("UpdateCanvas", canvasOrder, transform);
            RectTransform rect = UiKit.CreateRect("Update", canvas.transform);
            UiKit.Stretch(rect);
            rect.gameObject.SetActive(false);
            screen = rect.gameObject.AddComponent<UpdateScreen>();
            screen.manager = manager;
            screen.Initialize(Game.ui, rect);
        }

        void Update()
        {
            if (screen == null) return;
            bool atMenu = Game.session == null || Game.session.state == SessionState.Menu;
            bool wanted = atMenu && (manager.isBusy || manager.state == UpdateState.Blocked || manager.state == UpdateState.Failed);
            if (wanted && !screen.isOpen) screen.Open();
            else if (!wanted && screen.isOpen) screen.Close();
        }
    }

    public class UpdateScreen : UiScreen
    {
        const float columnWidth = 980f;
        const float headerHeight = 172f;
        const float smallestNotes = 130f;
        const float largestNotes = 420f;

        public UpdateManager manager;

        readonly StringBuilder builder = new StringBuilder(256);
        TextMeshProUGUI titleLabel;
        TextMeshProUGUI messageLabel;
        TextMeshProUGUI notesTitle;
        TextMeshProUGUI notesLabel;
        TextMeshProUGUI statusLabel;
        TextMeshProUGUI percentLabel;
        RectTransform content;
        RectTransform notesPanel;
        RectTransform barFrame;
        RectTransform barFill;
        RectTransform shine;
        Button retryButton;
        Button pageButton;
        Button playButton;
        UiCoreTween tween;
        int shownChanges = -1;
        int shownPercent = -1;
        float textClock;
        float shownProgress;

        public override bool closeOnEscape => false;

        protected override void Build()
        {
            Image background = UiKit.Panel(rect, "Background", new Color(0.04f, 0.05f, 0.06f, 1f));
            UiKit.Stretch(background.rectTransform);
            Image glow = UiKit.Panel(rect, "Glow", new Color(0.98f, 0.72f, 0.22f, 0.018f), false);
            glow.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(glow.rectTransform);
            content = UiKit.CreateRect("Content", rect);
            UiKit.Place(content, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(columnWidth, 860f));
            TextMeshProUGUI brand = UiCoreStyle.Line(UiCoreStyle.Text(content, "Brand", "ILHADO", 72f, UiTheme.text, TextAlignmentOptions.Center));
            brand.fontStyle = FontStyles.Bold;
            brand.characterSpacing = 12f;
            UiCoreStyle.TopLeft(brand.rectTransform, 0f, 0f, columnWidth, 86f);
            titleLabel = UiCoreStyle.Line(UiCoreStyle.Text(content, "Title", string.Empty, 34f, UiTheme.accent, TextAlignmentOptions.Center));
            UiCoreStyle.TopLeft(titleLabel.rectTransform, 0f, 96f, columnWidth, 48f);
            Image notes = UiKit.Panel(content, "Notes", UiTheme.panel, false);
            notesPanel = notes.rectTransform;
            UiCoreStyle.TopLeft(notesPanel, 0f, headerHeight, columnWidth, largestNotes);
            UiKit.Outline(notesPanel, UiTheme.border);
            notesTitle = UiCoreStyle.Line(UiKit.Label(notesPanel, "NotesTitle", "O QUE MUDOU", UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.TopLeft));
            notesTitle.fontStyle = FontStyles.Bold;
            notesTitle.characterSpacing = 4f;
            UiKit.Stretch(notesTitle.rectTransform, 28f, 28f, 20f, 0f);
            notesLabel = UiKit.Label(notesPanel, "NotesText", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.TopLeft);
            notesLabel.lineSpacing = 10f;
            notesLabel.overflowMode = TextOverflowModes.Ellipsis;
            UiKit.Stretch(notesLabel.rectTransform, 28f, 28f, 56f, 20f);
            messageLabel = UiKit.Label(content, "Message", string.Empty, UiTheme.bodySize + 2f, UiTheme.text, TextAlignmentOptions.Center);
            UiCoreStyle.TopLeft(messageLabel.rectTransform, 40f, headerHeight, columnWidth - 80f, largestNotes);
            Image frame = UiKit.Panel(content, "Bar", UiTheme.barBackground, false);
            barFrame = frame.rectTransform;
            UiCoreStyle.TopLeft(barFrame, 0f, 598f, columnWidth, 26f);
            UiKit.Outline(barFrame, UiTheme.border);
            Image fill = UiKit.Panel(barFrame, "Fill", UiTheme.accent, false);
            barFill = fill.rectTransform;
            barFill.gameObject.AddComponent<RectMask2D>();
            Image light = UiKit.Panel(barFill, "Shine", new Color(1f, 1f, 1f, 0.22f), false);
            light.sprite = UiCoreStyle.horizontalFadeSprite;
            shine = light.rectTransform;
            UiKit.Place(shine, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(180f, 26f));
            statusLabel = UiCoreStyle.Line(UiKit.Label(content, "Status", string.Empty, UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Left));
            UiCoreStyle.TopLeft(statusLabel.rectTransform, 0f, 634f, columnWidth - 120f, 32f);
            percentLabel = UiCoreStyle.Line(UiKit.Label(content, "Percent", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Right));
            percentLabel.fontStyle = FontStyles.Bold;
            UiCoreStyle.TopLeft(percentLabel.rectTransform, columnWidth - 120f, 634f, 120f, 32f);
            retryButton = UiCoreStyle.AccentButton(content, "Retry", "Tentar de novo", () => manager.Begin());
            pageButton = UiCoreStyle.Button(content, "Page", "Abrir página de downloads", () => manager.OpenPage());
            playButton = UiCoreStyle.Button(content, "Play", "Jogar sem atualizar", () => manager.Postpone());
            tween = UiCoreTween.Attach(content, 0.25f);
        }

        protected override void OnOpened()
        {
            shownChanges = -1;
            shownPercent = -1;
            shownProgress = 0f;
            tween.In(new Vector2(0f, -14f));
            Refresh();
        }

        protected override void OnClosed()
        {
            UiCoreStyle.ClearSelection();
            if (Game.ui != null && Game.ui.mainMenu != null && Game.ui.mainMenu.isOpen) Game.ui.mainMenu.FocusDefault();
        }

        void Update()
        {
            if (manager == null) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (shownChanges != manager.changes) Refresh();
            float target = manager.state == UpdateState.Installing ? 1f : manager.progress;
            shownProgress = target < shownProgress - 0.2f ? target : Mathf.MoveTowards(shownProgress, target, dt * Mathf.Max(0.5f, Mathf.Abs(target - shownProgress) * 6f));
            barFill.anchorMin = Vector2.zero;
            barFill.anchorMax = new Vector2(Mathf.Clamp01(shownProgress), 1f);
            barFill.offsetMin = Vector2.zero;
            barFill.offsetMax = Vector2.zero;
            shine.anchoredPosition = new Vector2(Mathf.Repeat(Time.unscaledTime * 420f, columnWidth + 360f) - 180f, 0f);
            int percent = Mathf.FloorToInt(Mathf.Clamp01(target) * 100f);
            if (percent != shownPercent)
            {
                shownPercent = percent;
                percentLabel.text = percent + "%";
            }
            textClock -= dt;
            if (textClock > 0f || manager.state != UpdateState.Downloading) return;
            textClock = 0.25f;
            ShowDownload();
        }

        void ShowDownload()
        {
            if (manager.message.Length > 0)
            {
                statusLabel.text = manager.message;
                return;
            }
            builder.Clear();
            builder.Append("Baixando ").Append(UpdateManager.Megabytes(manager.downloaded)).Append(" de ").Append(UpdateManager.Megabytes(manager.info.size)).Append(" MB");
            if (manager.bytesPerSecond > 1024f) builder.Append("  ·  ").Append(UpdateManager.Megabytes((long)manager.bytesPerSecond)).Append(" MB/s");
            statusLabel.text = builder.ToString();
        }

        void Refresh()
        {
            shownChanges = manager.changes;
            bool working = manager.isBusy;
            bool blocked = manager.state == UpdateState.Blocked;
            string version = manager.info != null ? manager.info.version : string.Empty;
            titleLabel.text = working ? "Atualizando para a versão " + version : blocked ? "Não deu para atualizar sozinho" : "A atualização falhou";
            notesPanel.gameObject.SetActive(working && FillNotes());
            messageLabel.gameObject.SetActive(!working);
            messageLabel.text = working ? string.Empty : UiCoreStyle.Escape(manager.message);
            barFrame.gameObject.SetActive(working);
            statusLabel.gameObject.SetActive(working);
            percentLabel.gameObject.SetActive(working);
            if (manager.state == UpdateState.Downloading) ShowDownload();
            else statusLabel.text = manager.message;
            retryButton.gameObject.SetActive(manager.state == UpdateState.Failed);
            pageButton.gameObject.SetActive(!working);
            playButton.gameObject.SetActive(manager.state != UpdateState.Installing);
            UiCoreStyle.SetCaption(playButton, working ? "Jogar sem atualizar" : "Jogar assim mesmo");
            Arrange(working);
            Button first = retryButton.gameObject.activeSelf ? retryButton : pageButton.gameObject.activeSelf ? pageButton : null;
            if (first != null) UiCoreStyle.Select(first);
            else UiCoreStyle.ClearSelection();
        }

        bool FillNotes()
        {
            string[] notes = manager.info != null ? manager.info.notes : null;
            if (notes == null || notes.Length == 0) return false;
            builder.Clear();
            for (int i = 0; i < notes.Length && i < 12; i++)
            {
                string note = notes[i] != null ? notes[i].Replace("**", string.Empty).Replace("`", string.Empty).Trim() : string.Empty;
                if (note.Length == 0) continue;
                if (note.Length > 160) note = note.Substring(0, 160) + "...";
                if (builder.Length > 0) builder.Append('\n');
                builder.Append("<indent=0>•</indent><indent=26>").Append(UiCoreStyle.Escape(note)).Append("</indent>");
            }
            notesLabel.text = builder.ToString();
            return builder.Length > 0;
        }

        void Arrange(bool working)
        {
            float y = headerHeight;
            if (notesPanel.gameObject.activeSelf)
            {
                float height = Mathf.Clamp(notesLabel.GetPreferredValues(notesLabel.text, columnWidth - 56f, 0f).y + 84f, smallestNotes, largestNotes);
                UiCoreStyle.TopLeft(notesPanel, 0f, y, columnWidth, height);
                y += height + 44f;
            }
            else if (!working)
            {
                float height = messageLabel.GetPreferredValues(messageLabel.text, columnWidth - 80f, 0f).y + 12f;
                UiCoreStyle.TopLeft(messageLabel.rectTransform, 40f, y, columnWidth - 80f, height);
                y += height + 48f;
            }
            if (working)
            {
                UiCoreStyle.TopLeft(barFrame, 0f, y, columnWidth, 26f);
                UiCoreStyle.TopLeft(statusLabel.rectTransform, 0f, y + 36f, columnWidth - 120f, 32f);
                UiCoreStyle.TopLeft(percentLabel.rectTransform, columnWidth - 120f, y + 36f, 120f, 32f);
                y += 110f;
            }
            LayoutButtons(y);
            content.sizeDelta = new Vector2(columnWidth, y + 54f);
        }

        void LayoutButtons(float y)
        {
            Button[] buttons = { retryButton, pageButton, playButton };
            float[] widths = { 240f, 320f, 260f };
            float total = -16f;
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].gameObject.activeSelf) total += widths[i] + 16f;
            }
            float x = (columnWidth - total) * 0.5f;
            for (int i = 0; i < buttons.Length; i++)
            {
                if (!buttons[i].gameObject.activeSelf) continue;
                UiCoreStyle.TopLeft((RectTransform)buttons[i].transform, x, y, widths[i], 54f);
                x += widths[i] + 16f;
            }
        }
    }
}
