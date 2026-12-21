using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudPrompt : MonoBehaviour, IHudElement
    {
        public float promptOffset = -62f;
        public float progressOffset = -122f;
        public float buildBottom = 182f;

        Hud hud;
        RectTransform promptPanel;
        TextMeshProUGUI promptLabel;
        UiCoreTween promptTween;
        string shownPrompt;
        bool promptShown;
        RectTransform progressRoot;
        Image progressFill;
        TextMeshProUGUI progressLabel;
        ItemDefinition progressItem;
        bool progressShown;
        RectTransform buildPanel;
        TextMeshProUGUI buildLabel;
        TextMeshProUGUI buildTitle;
        string shownHint;
        int shownValid = -1;
        bool buildShown;

        public void Build(Hud owner)
        {
            hud = owner;
            Image prompt = UiKit.Panel(transform, "Interaction", new Color(UiTheme.panel.r, UiTheme.panel.g, UiTheme.panel.b, 0.88f), false);
            promptPanel = prompt.rectTransform;
            UiKit.Place(promptPanel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, promptOffset), new Vector2(240f, 40f));
            UiKit.Outline(promptPanel, UiTheme.border, 1f);
            promptLabel = UiCoreStyle.Line(UiKit.Label(promptPanel, "Text", string.Empty, UiTheme.bodySize - 1f, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(promptLabel.rectTransform, 14f, 14f, 0f, 0f);
            promptTween = UiCoreTween.Attach(promptPanel, 0.1f);
            promptTween.Hide();
            progressRoot = UiKit.CreateRect("Progress", transform);
            UiKit.Place(progressRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, progressOffset), new Vector2(280f, 40f));
            progressLabel = UiCoreStyle.Line(UiCoreStyle.Text(progressRoot, "Label", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Place(progressLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(280f, 22f));
            Image progressBack = UiKit.Bar(progressRoot, "Bar", UiTheme.good, out progressFill);
            UiKit.Place(progressBack.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 4f), new Vector2(260f, 10f));
            UiKit.Outline(progressBack.rectTransform, UiTheme.border, 1f);
            progressRoot.gameObject.SetActive(false);
            Image build = UiKit.Panel(transform, "BuildHint", new Color(UiTheme.panel.r, UiTheme.panel.g, UiTheme.panel.b, 0.88f), false);
            buildPanel = build.rectTransform;
            UiKit.Place(buildPanel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, buildBottom), new Vector2(520f, 58f));
            UiKit.Outline(buildPanel, UiTheme.border, 1f);
            buildTitle = UiCoreStyle.Line(UiKit.Label(buildPanel, "Title", "MODO DE CONSTRUÇÃO  ·  [B] sair", UiTheme.tinySize, UiTheme.accent, TextAlignmentOptions.Top));
            buildTitle.fontStyle = FontStyles.Bold;
            buildTitle.characterSpacing = 2f;
            UiKit.Stretch(buildTitle.rectTransform, 12f, 12f, 6f, 30f);
            buildLabel = UiCoreStyle.Line(UiKit.Label(buildPanel, "Hint", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Bottom));
            UiKit.Stretch(buildLabel.rectTransform, 14f, 14f, 24f, 8f);
            buildPanel.gameObject.SetActive(false);
        }

        void Update()
        {
            PlayerAgent player = Game.localPlayer;
            bool gameplay = hud != null && hud.showGameplay && player != null && player.isAlive;
            UpdatePrompt(gameplay ? player : null);
            UpdateProgress(gameplay ? player : null);
            UpdateBuild(hud != null && hud.isVisible && player != null && player.isAlive ? player : null);
        }

        void UpdatePrompt(PlayerAgent player)
        {
            PlayerInteractor interactor = player != null ? player.interactor : null;
            string text = interactor != null ? interactor.currentPrompt : null;
            if (player != null && string.IsNullOrEmpty(text)) text = AirstrikeRadio.prompt;
            bool show = !string.IsNullOrEmpty(text);
            if (show && text != shownPrompt)
            {
                shownPrompt = text;
                string formatted = Format(text);
                promptLabel.text = formatted;
                float width = promptLabel.GetPreferredValues(formatted).x + 32f;
                promptPanel.sizeDelta = new Vector2(Mathf.Clamp(width, 120f, 720f), 40f);
            }
            if (show == promptShown) return;
            promptShown = show;
            if (show) promptTween.In(new Vector2(0f, -6f));
            else
            {
                promptTween.Out(Vector2.zero, true);
                shownPrompt = null;
            }
        }

        static string Format(string prompt)
        {
            if (prompt.Length < 3 || prompt[0] != '[') return prompt;
            if (prompt.StartsWith("[E]")) prompt = "[" + GameInput.KeyLabel(GameButton.Interact) + "]" + prompt.Substring(3);
            int close = prompt.IndexOf(']');
            if (close <= 0 || close > 12) return prompt;
            return "<b>" + UiKit.Colored(prompt.Substring(0, close + 1), UiTheme.accent) + "</b>" + prompt.Substring(close + 1);
        }

        void UpdateProgress(PlayerAgent player)
        {
            WeaponController weapon = player != null ? player.weapon : null;
            float progress = weapon != null ? weapon.useProgress01 : 0f;
            bool show = progress > 0f && progress < 1f;
            if (show != progressShown)
            {
                progressShown = show;
                progressRoot.gameObject.SetActive(show);
                if (!show) progressItem = null;
            }
            if (!show) return;
            ItemDefinition item = weapon.heldItem;
            if (item != progressItem)
            {
                progressItem = item;
                progressLabel.text = item != null ? "Usando " + item.displayName + "..." : "Usando...";
            }
            progressFill.fillAmount = progress;
        }

        void UpdateBuild(PlayerAgent player)
        {
            BuildTool tool = player != null ? player.buildTool : null;
            bool show = tool != null && tool.isActive;
            if (show != buildShown)
            {
                buildShown = show;
                buildPanel.gameObject.SetActive(show);
                shownHint = null;
                shownValid = -1;
            }
            if (!show) return;
            string hint = tool.hint;
            int valid = tool.lastValid ? 1 : 0;
            if (hint == shownHint && valid == shownValid) return;
            buildTitle.text = "MODO DE CONSTRUÇÃO  ·  [" + GameInput.KeyLabel(GameButton.Build) + "] sair";
            shownHint = hint;
            shownValid = valid;
            string text = string.IsNullOrEmpty(hint) ? "Escolha uma peça no menu de construção" : hint;
            buildLabel.text = text;
            buildLabel.color = valid == 1 ? UiTheme.text : new Color(1f, 0.55f, 0.5f, 1f);
            float width = Mathf.Max(buildLabel.GetPreferredValues(text).x, buildTitle.GetPreferredValues(buildTitle.text).x) + 36f;
            buildPanel.sizeDelta = new Vector2(Mathf.Clamp(width, 320f, 1000f), 58f);
        }
    }
}
