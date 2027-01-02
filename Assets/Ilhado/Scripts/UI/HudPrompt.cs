using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudPrompt : MonoBehaviour, IHudElement, IHudLayer
    {
        public float promptOffset = -62f;
        public float progressOffset = -122f;
        const float buildHeight = 76f;

        Hud hud;
        UiPrompt prompt;
        UiCoreTween promptTween;
        string shownPrompt;
        int promptVersion = -1;
        bool promptShown;
        RectTransform progressRoot;
        Image progressFill;
        TextMeshProUGUI progressLabel;
        ItemDefinition progressItem;
        bool progressShown;
        RectTransform buildPanel;
        TextMeshProUGUI buildLabel;
        UiHints buildKeys;
        string shownHint;
        float shownKeys;
        int shownVersion = -1;
        bool buildShown;
        HudSlot buildSlot;

        public bool isEmpty => !progressShown && !buildShown && !prompt.rect.gameObject.activeSelf;

        public void Build(Hud owner)
        {
            hud = owner;
            prompt = UiPrompt.Create(transform, "Interaction");
            UiKit.Place(prompt.rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, promptOffset), prompt.rect.sizeDelta);
            promptTween = UiCoreTween.Attach(prompt.rect, 0.1f);
            promptTween.Hide();
            progressRoot = UiKit.CreateRect("Progress", transform);
            UiKit.Place(progressRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, progressOffset), new Vector2(280f, 40f));
            progressLabel = UiCoreStyle.Line(UiCoreStyle.Text(progressRoot, "Label", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Place(progressLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(280f, 22f));
            Image progressBack = UiKit.Bar(progressRoot, "Bar", UiTheme.good, out progressFill);
            UiKit.Place(progressBack.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 4f), new Vector2(260f, 10f));
            UiKit.Outline(progressBack.rectTransform, UiTheme.border, 1f);
            progressRoot.gameObject.SetActive(false);
            Image build = UiKit.Panel(transform, "BuildHint", InventoryUi.WithAlpha(UiTheme.panel, 0.9f), false);
            buildPanel = build.rectTransform;
            UiKit.Place(buildPanel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(520f, buildHeight));
            buildSlot = hud.stack.Add(HudZone.Hotbar, buildPanel, 20);
            InventoryUi.Frame(buildPanel, UiTheme.border, 1f);
            buildLabel = UiCoreStyle.Line(UiKit.Label(buildPanel, "Hint", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(buildLabel.rectTransform, 14f, 14f, 9f, buildHeight - 35f);
            buildKeys = UiHints.Create(buildPanel);
            buildKeys.rectTransform.anchoredPosition = new Vector2(0f, 10f);
            buildPanel.gameObject.SetActive(false);
        }

        void Update()
        {
            PlayerAgent player = Game.localPlayer;
            bool gameplay = hud != null && hud.showGameplay && player != null && player.isAlive;
            UpdatePrompt(gameplay ? player : null);
            UpdateProgress(gameplay ? player : null);
            UpdateBuild(gameplay ? player : null);
        }

        void UpdatePrompt(PlayerAgent player)
        {
            PlayerInteractor interactor = player != null ? player.interactor : null;
            string text = EnemyBehaviourParasite.Prompt(player);
            if (string.IsNullOrEmpty(text)) text = HudParachute.Prompt(player);
            if (string.IsNullOrEmpty(text)) text = interactor != null ? interactor.currentPrompt : null;
            if (player != null && string.IsNullOrEmpty(text)) text = AirstrikeRadio.prompt ?? MoleAim.prompt ?? SupplyDropSystem.prompt ?? FishingRod.prompt ?? FarmHand.prompt;
            bool show = !string.IsNullOrEmpty(text);
            if (show && (text != shownPrompt || promptVersion != GameInput.bindingsVersion))
            {
                shownPrompt = text;
                promptVersion = GameInput.bindingsVersion;
                prompt.SetSentence(text.StartsWith("[E]") ? "[" + GameInput.KeyLabel(GameButton.Interact) + "]" + text.Substring(3) : text);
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
                buildSlot.Show(show, buildHeight);
                buildPanel.gameObject.SetActive(show);
                shownHint = null;
            }
            if (!show) return;
            string hint = tool.hint;
            buildKeys.Set(tool.hintKeys);
            if (hint == shownHint && buildKeys.width == shownKeys && shownVersion == GameInput.bindingsVersion) return;
            shownHint = hint;
            shownKeys = buildKeys.width;
            shownVersion = GameInput.bindingsVersion;
            buildLabel.text = string.IsNullOrEmpty(hint) ? "Escolha uma peça" : hint;
            float width = Mathf.Max(UiCoreStyle.Measure(buildLabel, buildLabel.text).x, buildKeys.width) + 40f;
            buildPanel.sizeDelta = new Vector2(Mathf.Clamp(width, 260f, 1000f), buildHeight);
        }
    }
}
